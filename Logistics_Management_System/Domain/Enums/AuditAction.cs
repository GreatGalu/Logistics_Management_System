namespace Logistics_Management_System.Domain.Enums;

/// <summary>
/// Tipo de evento registrado en la pila de auditoría. Determina cómo se revierte.
/// </summary>
public enum AuditAction
{
    /// <summary>Evento solo informativo; no se revierte nada.</summary>
    Informational,

    /// <summary>Registro de un pedido nuevo.</summary>
    OrderRegistered,

    /// <summary>Despacho de un pedido desde la cola de prioridad.</summary>
    OrderDispatched
}
