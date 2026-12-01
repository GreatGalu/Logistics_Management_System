namespace Logistics_Management_System.Domain.Entities;


public sealed class Vehicle
{
    public string VehicleId { get; }
    public string LicensePlate { get; set; }
    public double MaxWeightKg { get; }
    public int MaxPackageCount { get; }
    public Order[] AssignedOrders { get; private set; }

    public int AssignedOrderCount { get; private set; }

    public Vehicle(string vehicleId, string licensePlate, double maxWeightKg, int maxPackageCount)
    {
        VehicleId = vehicleId;
        LicensePlate = licensePlate;
        MaxWeightKg = maxWeightKg;
        MaxPackageCount = maxPackageCount;
        AssignedOrders = new Order[maxPackageCount];
        AssignedOrderCount = 0;
    }
    public double CurrentWeightKg()
    {
        double total = 0;
        for (int i = 0; i < AssignedOrderCount; i++)
            total += AssignedOrders[i].TotalWeightKg();
        return total;
    }
    public bool TryLoadOrder(Order order)
    {
        if (AssignedOrderCount >= MaxPackageCount)
            return false;
        if (CurrentWeightKg() + order.TotalWeightKg() > MaxWeightKg)
            return false;
        if (AssignedOrderCount == AssignedOrders.Length)
        {
            Order[] expanded = new Order[AssignedOrders.Length * 2];
            for (int i = 0; i < AssignedOrderCount; i++)
                expanded[i] = AssignedOrders[i];
            AssignedOrders = expanded;
        }

        AssignedOrders[AssignedOrderCount++] = order;
        return true;
    }

    /// <summary>
    /// Baja el último pedido cargado (LIFO), para revertir un despacho.
    /// </summary>
    /// <returns>El pedido retirado, o <c>null</c> si el vehículo está vacío.</returns>
    public Order? UnloadLastOrder()
    {
        if (AssignedOrderCount == 0)
            return null;

        Order order = AssignedOrders[--AssignedOrderCount];
        AssignedOrders[AssignedOrderCount] = default!; // Nulificar referencia huérfana
        return order;
    }
    public override string ToString() =>
        $"{VehicleId} ({LicensePlate}) — Carga: {CurrentWeightKg():F2}/{MaxWeightKg} kg " +
        $"| Pedidos: {AssignedOrderCount}/{MaxPackageCount}";
}