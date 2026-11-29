using Logistics_Management_System.Domain.Enums;
using System.IO.Packaging;

namespace Logistics_Management_System.Domain.Entities;

public sealed class Order
{
    public int OrderId { get; }
    public Customer Customer { get; }
    public Package[] Packages { get; private set; }
    public int PackageCount { get; private set; }
    public OrderStatus Status { get; set; }
    public ShipmentPriority Priority { get; private set; }
    public DateTime CreatedAt { get; }
    private const int InitialCapacity = 4; 
    public Order(int orderId, Customer customer)
    {
        OrderId = orderId;
        Customer = customer;
        Packages = new Package[InitialCapacity];
        PackageCount = 0;
        Status = OrderStatus.Pending;
        Priority = ShipmentPriority.Standard;
        CreatedAt = DateTime.Now;
    }
    public void AddPackage(Package package)
    {
        if (PackageCount == Packages.Length)
        {
            Package[] expanded = new Package[Packages.Length * 2];
            for (int i = 0; i < PackageCount; i++)
                expanded[i] = Packages[i];
            Packages = expanded;
        }

        Packages[PackageCount++] = package;

        if ((int)package.Priority < (int)Priority)
            Priority = package.Priority;
    }

    public double TotalWeightKg()
    {
        double total = 0;
        for (int i = 0; i < PackageCount; i++)
            total += Packages[i].WeightKg;
        return total;
    }
    public override string ToString() =>
        $"Pedido #{OrderId} | Cliente: {Customer.FullName} | " +
        $"Paquetes: {PackageCount} | Estado: {Status} | Prioridad: {Priority}";
}
