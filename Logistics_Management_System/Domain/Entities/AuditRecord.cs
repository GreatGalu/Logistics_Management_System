using Logistics_Management_System.Domain.Enums;

namespace Logistics_Management_System.Domain.Entities;

/// <summary>
/// Registro de la pila de auditoría. Guarda lo necesario para revertir el evento (Undo).
/// </summary>
public sealed class AuditRecord
{
    public DateTime Timestamp { get; }
    public string Description { get; }
    public int OrderId { get; }
    public AuditAction Action { get; }
    public Order? Order { get; }

    /// <summary>Estado del pedido antes del evento.</summary>
    public OrderStatus PreviousStatus { get; }

    /// <summary>Indica si el despacho cargó el pedido al vehículo.</summary>
    public bool LoadedToVehicle { get; }

    /// <summary>
    /// Crea un registro informativo que no se revierte.
    /// </summary>
    public AuditRecord(int orderId, string description)
    {
        OrderId = orderId;
        Description = description;
        Timestamp = DateTime.Now;
        Action = AuditAction.Informational;
    }

    /// <summary>
    /// Crea un registro revertible asociado a un pedido.
    /// </summary>
    public AuditRecord(AuditAction action, Order order, string description,
                       OrderStatus previousStatus, bool loadedToVehicle = false)
        : this(order.OrderId, description)
    {
        Action = action;
        Order = order;
        PreviousStatus = previousStatus;
        LoadedToVehicle = loadedToVehicle;
    }

    public override string ToString() =>
        $"[{Timestamp:HH:mm:ss}] Pedido #{OrderId}: {Description}";
}