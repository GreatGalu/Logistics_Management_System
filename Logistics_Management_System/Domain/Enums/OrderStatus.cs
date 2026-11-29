namespace Logistics_Management_System.Domain.Enums;

/// <summary>
/// Representa los posibles estados del ciclo de vida de un pedido.
/// </summary>
public enum OrderStatus
{
    /// <summary>Pedido registrado en el sistema, pendiente de despacho.</summary>
    Pending,

    /// <summary>Pedido asignado a un vehículo y en tránsito.</summary>
    InTransit,

    /// <summary>Pedido entregado satisfactoriamente al cliente.</summary>
    Delivered,

    /// <summary>Pedido cancelado antes de ser despachado.</summary>
    Cancelled
}
