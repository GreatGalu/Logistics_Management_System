using Logistics_Management_System.Domain.Enums;

namespace Logistics_Management_System.Domain.Entities;

public sealed class LogisticsNode
{
    public int NodeId { get; }
    public string Name { get; set; }
    public LogisticsNodeType NodeType { get; set; }

    public LogisticsNode(int nodeId, string name, LogisticsNodeType nodeType)
    {
        NodeId = nodeId;
        Name = name;
        NodeType = nodeType;
    }
    public override string ToString() => $"[{NodeId}] {Name} ({NodeType})";
}
