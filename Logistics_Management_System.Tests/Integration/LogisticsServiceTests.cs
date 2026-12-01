using Logistics_Management_System.Domain.Entities;
using Logistics_Management_System.Domain.Enums;
using Logistics_Management_System.Services;
using Xunit;

namespace Logistics_Management_System.Tests.Integration;

public class LogisticsServiceTests
{
    private static Order Register(LogisticsService service, string tracking,
                                  ShipmentPriority priority = ShipmentPriority.Standard,
                                  double weightKg = 1.0) =>
        service.RegisterOrder("Cliente Prueba", "Calle 1", "00000",
                              tracking, "Paquete de prueba", weightKg, priority);

    [Fact]
    public void ServicioNuevo_SinPedidosNiRegistros()
    {
        LogisticsService service = new();

        Assert.Equal(0, service.QueuedOrderCount);
        Assert.Equal(0, service.AuditStackDepth);
        Assert.Equal(0, service.IndexedPackageCount);
        Assert.Equal(0, service.GetAllOrders().Count);
    }

    [Fact]
    public void RegisterOrder_ActualizaTodasLasEstructuras()
    {
        LogisticsService service = new();

        Order order = Register(service, "GUIA-001");

        Assert.Equal(1, service.QueuedOrderCount);
        Assert.Equal(1, service.AuditStackDepth);
        Assert.Equal(1, service.IndexedPackageCount);
        Assert.NotNull(service.FindPackageByTracking("GUIA-001"));
        Assert.Same(order, service.GetAllOrders().Orders[0]);
    }

    [Fact]
    public void RegisterOrder_GuiaDuplicada_LanzaExcepcionYNoModificaEstado()
    {
        LogisticsService service = new();
        Register(service, "GUIA-001");

        Assert.Throws<InvalidOperationException>(() => Register(service, "GUIA-001"));

        Assert.Equal(1, service.QueuedOrderCount);
        Assert.Equal(1, service.AuditStackDepth);
        Assert.Equal(1, service.IndexedPackageCount);
        Assert.Equal(1, service.GetAllOrders().Count);
    }

    [Fact]
    public void RegisterOrder_PesoInvalido_LanzaExcepcionYNoModificaEstado()
    {
        LogisticsService service = new();

        Assert.Throws<ArgumentException>(() => Register(service, "GUIA-001", weightKg: 0));

        Assert.Equal(0, service.QueuedOrderCount);
        Assert.Equal(0, service.IndexedPackageCount);
        Assert.Null(service.FindPackageByTracking("GUIA-001"));
    }

    [Fact]
    public void DispatchNextOrder_ColaVacia_DevuelveNull()
    {
        LogisticsService service = new();

        Assert.Null(service.DispatchNextOrder());
    }

    [Fact]
    public void DispatchNextOrder_ExpressSaleAntesQueStandard()
    {
        LogisticsService service = new();
        Register(service, "STD-1", ShipmentPriority.Standard);
        Order express = Register(service, "EXP-1", ShipmentPriority.Express);

        Assert.Same(express, service.DispatchNextOrder());
    }

    [Fact]
    public void DispatchNextOrder_CambiaEstadoYRegistraAuditoria()
    {
        LogisticsService service = new();
        Register(service, "GUIA-001");

        Order? dispatched = service.DispatchNextOrder();

        Assert.NotNull(dispatched);
        Assert.Equal(OrderStatus.InTransit, dispatched!.Status);
        Assert.Equal(0, service.QueuedOrderCount);
        Assert.Equal(2, service.AuditStackDepth);
        Assert.Equal(1, service.DefaultVehicle.AssignedOrderCount);
    }

    [Fact]
    public void DispatchNextOrder_ExcedeCapacidadDelVehiculo_SeDespachaSinAsignar()
    {
        LogisticsService service = new();
        Register(service, "PESADO-1", weightKg: 600);

        Order? dispatched = service.DispatchNextOrder();

        Assert.Equal(OrderStatus.InTransit, dispatched!.Status);
        Assert.Equal(0, service.DefaultVehicle.AssignedOrderCount);
        Assert.Contains("capacidad excedida", service.UndoLastAction()!.Description);
    }

    [Fact]
    public void UndoLastAction_PilaVacia_DevuelveNull()
    {
        LogisticsService service = new();

        Assert.Null(service.UndoLastAction());
    }

    [Fact]
    public void UndoLastAction_DevuelveElUltimoEvento()
    {
        LogisticsService service = new();
        Register(service, "GUIA-001");
        Order second = Register(service, "GUIA-002");

        AuditRecord? record = service.UndoLastAction();

        Assert.Equal(second.OrderId, record!.OrderId);
        Assert.Equal(1, service.AuditStackDepth);
    }

    [Fact]
    public void FindPackageByTracking_GuiaInexistente_DevuelveNull()
    {
        LogisticsService service = new();
        Register(service, "GUIA-001");

        Assert.Null(service.FindPackageByTracking("NO-EXISTE"));
    }

    [Fact]
    public void GetAllPackagesOrdered_DevuelveGuiasEnOrden()
    {
        LogisticsService service = new();
        Register(service, "C-3");
        Register(service, "A-1");
        Register(service, "B-2");

        Package[] packages = service.GetAllPackagesOrdered();

        Assert.Equal("A-1", packages[0].TrackingNumber);
        Assert.Equal("B-2", packages[1].TrackingNumber);
        Assert.Equal("C-3", packages[2].TrackingNumber);
    }

    [Fact]
    public void GetAllOrders_MasPedidosQueLaCapacidadInicial_CreceArreglo()
    {
        LogisticsService service = new();
        for (int i = 0; i < 20; i++)
            Register(service, $"GUIA-{i:D2}");

        (Order[] orders, int count) = service.GetAllOrders();

        Assert.Equal(20, count);
        Assert.Equal("GUIA-19", orders[19].Packages[0].TrackingNumber);
    }

    [Fact]
    public void CalculateOptimalRoute_DevuelveDistanciaYDescripcion()
    {
        LogisticsService service = new();

        (double distance, string description) = service.CalculateOptimalRoute(0, 5);

        Assert.Equal(31, distance);
        Assert.Equal("Centro Norte → Almacén Este → Punto B → Almacén Oeste", description);
    }

    [Fact]
    public void CalculateOptimalRoute_SinRuta_DevuelveMensaje()
    {
        LogisticsService service = new();

        (double distance, string description) = service.CalculateOptimalRoute(5, 0);

        Assert.Equal(double.MaxValue, distance);
        Assert.Equal("Sin ruta disponible entre los nodos seleccionados.", description);
    }

    [Fact]
    public void Undo_Registro_QuitaPedidoDelIndiceHistorialYCola()
    {
        LogisticsService service = new();
        Order order = Register(service, "GUIA-001");

        service.UndoLastAction();

        Assert.Equal(OrderStatus.Cancelled, order.Status);
        Assert.Null(service.FindPackageByTracking("GUIA-001"));
        Assert.Equal(0, service.IndexedPackageCount);
        Assert.Equal(0, service.GetAllOrders().Count);
        Assert.Equal(0, service.QueuedOrderCount);
        Assert.Null(service.DispatchNextOrder());
    }

    [Fact]
    public void Undo_Registro_PermiteRegistrarLaMismaGuiaDeNuevo()
    {
        LogisticsService service = new();
        Register(service, "GUIA-001");
        service.UndoLastAction();

        Order again = Register(service, "GUIA-001");

        Assert.Same(again, service.DispatchNextOrder());
    }

    [Fact]
    public void Undo_Despacho_RegresaPedidoAPendienteYALaCola()
    {
        LogisticsService service = new();
        Order order = Register(service, "GUIA-001");
        service.DispatchNextOrder();

        service.UndoLastAction();

        Assert.Equal(OrderStatus.Pending, order.Status);
        Assert.Equal(1, service.QueuedOrderCount);
        Assert.Equal(0, service.DefaultVehicle.AssignedOrderCount);
        Assert.Same(order, service.DispatchNextOrder());
    }

    [Fact]
    public void Undo_DespachoSinAsignarVehiculo_NoBajaOtroPedido()
    {
        LogisticsService service = new();
        Order light = Register(service, "LIGERO-1", ShipmentPriority.Express);
        Register(service, "PESADO-1", weightKg: 600);
        service.DispatchNextOrder();
        service.DispatchNextOrder();

        service.UndoLastAction();

        Assert.Equal(1, service.DefaultVehicle.AssignedOrderCount);
        Assert.Same(light, service.DefaultVehicle.AssignedOrders[0]);
        Assert.Equal(1, service.QueuedOrderCount);
    }

    [Fact]
    public void Undo_SecuenciaCompleta_RegresaAlEstadoInicial()
    {
        LogisticsService service = new();
        Register(service, "GUIA-001");
        Register(service, "GUIA-002");
        service.DispatchNextOrder();

        service.UndoLastAction();
        service.UndoLastAction();
        service.UndoLastAction();

        Assert.Equal(0, service.AuditStackDepth);
        Assert.Equal(0, service.QueuedOrderCount);
        Assert.Equal(0, service.IndexedPackageCount);
        Assert.Equal(0, service.GetAllOrders().Count);
        Assert.Equal(0, service.DefaultVehicle.AssignedOrderCount);
        Assert.Null(service.UndoLastAction());
    }

    [Fact]
    public void PedidoCanceladoConMayorPrioridad_SeDescartaAlDespachar()
    {
        LogisticsService service = new();
        Order standard = Register(service, "STD-1", ShipmentPriority.Standard);
        Register(service, "EXP-1", ShipmentPriority.Express);
        service.UndoLastAction();

        Assert.Equal(1, service.QueuedOrderCount);
        Assert.Same(standard, service.DispatchNextOrder());
        Assert.Equal(0, service.QueuedOrderCount);
        Assert.Null(service.DispatchNextOrder());
    }
}
