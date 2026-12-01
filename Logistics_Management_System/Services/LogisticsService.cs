using Logistics_Management_System.Algorithms;
using Logistics_Management_System.DataStructures;
using Logistics_Management_System.Domain.Entities;
using Logistics_Management_System.Domain.Enums;

namespace Logistics_Management_System.Services;

/// <summary>
/// Capa de aplicación que orquesta la lógica de negocio del sistema logístico.
/// La interfaz (MainForm) solo llama métodos de esta clase y nunca manipula
/// las estructuras de datos directamente.
/// </summary>
/// <remarks>
/// Responsabilidades:
/// • Registrar pedidos (ABB, cola de prioridad y pila de auditoría).
/// • Despachar el siguiente pedido según prioridad.
/// • Revertir el último registro o despacho (Undo) con la pila de auditoría.
/// • Consultar paquetes por guía en el ABB O(log n).
/// • Calcular y reconstruir rutas óptimas con Dijkstra.
/// • Inicializar la red logística de ejemplo.
/// </remarks>
public sealed class LogisticsService
{
    private readonly PackageBinarySearchTree         _packageIndex;
    private readonly MinHeapPriorityQueue<Order>     _dispatchQueue;
    private readonly LinkedAuditStack<AuditRecord>   _auditStack;
    private readonly WeightedGraph                   _logisticsGraph;

    private readonly Vehicle _defaultVehicle;

    private int _nextOrderId   = 1;
    private int _nextCustomerId = 1;

    private Order[] _allOrders;
    private int     _orderCount;

    // Pedidos cancelados por Undo que siguen dentro del heap (borrado perezoso)
    private int _cancelledInQueue;

    private readonly DijkstraRouter             _dijkstra;
    private readonly RecursivePathReconstructor _reconstructor;

    /// <summary>
    /// Inicializa las estructuras de datos y carga la red logística de ejemplo (6 nodos).
    /// </summary>
    public LogisticsService()
    {
        _packageIndex   = new PackageBinarySearchTree();
        _dispatchQueue  = new MinHeapPriorityQueue<Order>(32);
        _auditStack     = new LinkedAuditStack<AuditRecord>();
        _allOrders      = new Order[16];
        _orderCount     = 0;

        // Vehículo de demostración: 500 kg, hasta 50 pedidos
        _defaultVehicle = new Vehicle("VEH-001", "ABC-1234", 500.0, 50);

        _logisticsGraph = BuildSampleNetwork();
        _dijkstra       = new DijkstraRouter(_logisticsGraph);
        _reconstructor  = new RecursivePathReconstructor(_logisticsGraph);
    }

    /// <summary>Número de pedidos pendientes en la cola de despacho (sin contar cancelados).</summary>
    public int QueuedOrderCount => _dispatchQueue.Count - _cancelledInQueue;

    /// <summary>Número de registros en la pila de auditoría.</summary>
    public int AuditStackDepth => _auditStack.Count;

    /// <summary>Total de paquetes indexados en el ABB.</summary>
    public int IndexedPackageCount => _packageIndex.Count;

    /// <summary>Vehículo de demostración del sistema.</summary>
    public Vehicle DefaultVehicle => _defaultVehicle;

    /// <summary>Grafo de la red logística.</summary>
    public WeightedGraph LogisticsGraph => _logisticsGraph;

    /// <summary>
    /// Registra un pedido: lo indexa en el ABB, lo encola por prioridad
    /// (Express antes que Standard) y apila el evento en auditoría.
    /// </summary>
    /// <param name="customerName">Nombre del cliente.</param>
    /// <param name="address">Dirección de entrega.</param>
    /// <param name="postalCode">Código postal.</param>
    /// <param name="trackingNumber">Número de guía del paquete.</param>
    /// <param name="description">Descripción del contenido.</param>
    /// <param name="weightKg">Peso en kilogramos.</param>
    /// <param name="priority">Prioridad de envío.</param>
    /// <returns>El pedido recién creado.</returns>
    /// <exception cref="InvalidOperationException">Si la guía ya existe en el ABB.</exception>
    public Order RegisterOrder(string customerName, string address, string postalCode,
                               string trackingNumber, string description,
                               double weightKg, ShipmentPriority priority)
    {
        if (_packageIndex.Search(trackingNumber) is not null)
            throw new InvalidOperationException(
                $"El número de guía '{trackingNumber}' ya está registrado en el sistema.");

        Customer customer = new(_nextCustomerId++, customerName, address, postalCode,
                                 $"{customerName.Replace(" ", "").ToLower()}@email.com");

        Package package = new(trackingNumber, description, weightKg, postalCode, priority);

        Order order = new(_nextOrderId++, customer);
        order.AddPackage(package);

        _packageIndex.Insert(package);

        // Express = 1, por eso sale primero del min-heap
        _dispatchQueue.Enqueue(order, (double)priority);

        AppendOrder(order);

        _auditStack.Push(new AuditRecord(AuditAction.OrderRegistered, order,
            $"Pedido registrado. Paquete: {trackingNumber} | Prioridad: {priority}",
            OrderStatus.Pending));

        return order;
    }

    /// <summary>
    /// Despacha el pedido de mayor prioridad, lo marca como
    /// <see cref="OrderStatus.InTransit"/> y lo registra en auditoría.
    /// Los pedidos cancelados por Undo se descartan al salir del heap.
    /// </summary>
    /// <returns>El pedido despachado, o <c>null</c> si no hay pedidos pendientes.</returns>
    public Order? DispatchNextOrder()
    {
        Order? order = null;
        while (!_dispatchQueue.IsEmpty)
        {
            Order candidate = _dispatchQueue.Dequeue();
            if (candidate.Status == OrderStatus.Cancelled)
            {
                _cancelledInQueue--;
                continue;
            }
            order = candidate;
            break;
        }

        if (order is null) return null;

        OrderStatus previousStatus = order.Status;
        order.Status = OrderStatus.InTransit;

        // Puede fallar si el vehículo ya está lleno
        bool loaded = _defaultVehicle.TryLoadOrder(order);

        string nota = loaded
            ? $"Despachado → {_defaultVehicle.VehicleId}"
            : "Despachado (sin asignación de vehículo — capacidad excedida)";

        _auditStack.Push(new AuditRecord(AuditAction.OrderDispatched, order, nota,
                                         previousStatus, loaded));
        return order;
    }

    /// <summary>
    /// Revierte el último evento de la pila de auditoría (Undo, LIFO):
    /// • Registro: quita el paquete del ABB y del historial, y cancela el pedido en la cola.
    /// • Despacho: regresa el pedido a su estado anterior, lo baja del vehículo y lo vuelve a encolar.
    /// </summary>
    /// <returns>El registro revertido, o <c>null</c> si la pila está vacía.</returns>
    public AuditRecord? UndoLastAction()
    {
        if (_auditStack.IsEmpty) return null;

        AuditRecord record = _auditStack.Pop();

        switch (record.Action)
        {
            case AuditAction.OrderRegistered:
                RevertRegistration(record.Order!);
                break;
            case AuditAction.OrderDispatched:
                RevertDispatch(record);
                break;
        }

        return record;
    }

    /// <summary>
    /// Busca un paquete por número de guía en el ABB (O(log n) promedio).
    /// </summary>
    public Package? FindPackageByTracking(string trackingNumber) =>
        _packageIndex.Search(trackingNumber);

    /// <summary>
    /// Devuelve todos los paquetes ordenados por número de guía (In-Order).
    /// </summary>
    public Package[] GetAllPackagesOrdered() =>
        _packageIndex.GetAllInOrder();

    /// <summary>
    /// Devuelve el arreglo de pedidos registrados y su cantidad.
    /// </summary>
    public (Order[] Orders, int Count) GetAllOrders() => (_allOrders, _orderCount);

    /// <summary>
    /// Calcula la ruta óptima entre dos nodos de la red usando Dijkstra.
    /// </summary>
    /// <param name="sourceNode">Índice del nodo de origen.</param>
    /// <param name="destNode">Índice del nodo de destino.</param>
    /// <returns>Distancia mínima y descripción textual de la ruta.</returns>
    public (double Distance, string RouteDescription) CalculateOptimalRoute(int sourceNode, int destNode)
    {
        DijkstraRouter.DijkstraResult result = _dijkstra.ComputeShortestPaths(sourceNode);
        double  distance    = result.Distances[destNode];
        string  description = _reconstructor.BuildRouteDescription(result, destNode);
        return (distance, description);
    }

    /// <summary>
    /// Construye la red de ejemplo: 6 nodos y 8 aristas dirigidas (pesos en km).
    /// </summary>
    private WeightedGraph BuildSampleNetwork()
    {
        WeightedGraph graph = new(6);

        graph.AddNode(new LogisticsNode(0, "Centro Norte",  LogisticsNodeType.DistributionCenter));
        graph.AddNode(new LogisticsNode(1, "Almacén Este",  LogisticsNodeType.Warehouse));
        graph.AddNode(new LogisticsNode(2, "Centro Sur",    LogisticsNodeType.DistributionCenter));
        graph.AddNode(new LogisticsNode(3, "Punto A",       LogisticsNodeType.DeliveryPoint));
        graph.AddNode(new LogisticsNode(4, "Punto B",       LogisticsNodeType.DeliveryPoint));
        graph.AddNode(new LogisticsNode(5, "Almacén Oeste", LogisticsNodeType.Warehouse));

        graph.AddEdge(0, 1, 10);
        graph.AddEdge(0, 2, 20);
        graph.AddEdge(1, 3,  5);
        graph.AddEdge(1, 4, 15);
        graph.AddEdge(2, 4,  8);
        graph.AddEdge(2, 5, 12);
        graph.AddEdge(3, 5, 25);
        graph.AddEdge(4, 5,  6);

        return graph;
    }

    /// <summary>
    /// Como la pila es LIFO, el pedido a revertir siempre es el último del historial
    /// y sigue pendiente dentro del heap.
    /// </summary>
    private void RevertRegistration(Order order)
    {
        for (int i = 0; i < order.PackageCount; i++)
            _packageIndex.Delete(order.Packages[i].TrackingNumber);

        if (_orderCount > 0 && ReferenceEquals(_allOrders[_orderCount - 1], order))
            _allOrders[--_orderCount] = default!; // Nulificar referencia huérfana

        order.Status = OrderStatus.Cancelled;
        _cancelledInQueue++;
    }

    /// <summary>
    /// Como la pila es LIFO, si el pedido se cargó al vehículo es el último cargado.
    /// </summary>
    private void RevertDispatch(AuditRecord record)
    {
        Order order = record.Order!;

        if (record.LoadedToVehicle)
            _defaultVehicle.UnloadLastOrder();

        order.Status = record.PreviousStatus;
        _dispatchQueue.Enqueue(order, (double)order.Priority);
    }

    /// <summary>
    /// Agrega un pedido al historial, duplicando el arreglo si está lleno.
    /// </summary>
    private void AppendOrder(Order order)
    {
        if (_orderCount == _allOrders.Length)
        {
            Order[] expanded = new Order[_allOrders.Length * 2];
            for (int i = 0; i < _orderCount; i++)
                expanded[i] = _allOrders[i];
            _allOrders = expanded;
        }
        _allOrders[_orderCount++] = order;
    }
}