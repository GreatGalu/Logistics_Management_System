namespace Logistics_Management_System.Domain.Entities;
public sealed class AuditRecord
{
    public DateTime Timestamp { get; }
    public string Description { get; }
    public int OrderId { get; }
    public AuditRecord(int orderId, string description)
    {
        OrderId = orderId;
        Description = description;
        Timestamp = DateTime.Now;
    }
    public override string ToString() =>
        $"[{Timestamp:HH:mm:ss}] Pedido #{OrderId}: {Description}";
}
