using Logistics_Management_System.DataStructures;
using Logistics_Management_System.Domain.Entities;
using Logistics_Management_System.Domain.Enums;
using Xunit;

namespace Logistics_Management_System.Tests.DataStructures;

public class WeightedGraphTests
{
    [Theory]
    [InlineData(-1)]
    [InlineData(3)]
    public void AddNode_IdFueraDeRango_LanzaArgumentOutOfRangeException(int nodeId)
    {
        WeightedGraph graph = new(3);
        LogisticsNode node = new(nodeId, "Nodo", LogisticsNodeType.Warehouse);

        Assert.Throws<ArgumentOutOfRangeException>(() => graph.AddNode(node));
    }

    [Theory]
    [InlineData(-1, 0)]
    [InlineData(0, 3)]
    public void AddEdge_VerticeInvalido_LanzaArgumentOutOfRangeException(int from, int to)
    {
        WeightedGraph graph = new(3);

        Assert.Throws<ArgumentOutOfRangeException>(() => graph.AddEdge(from, to, 1));
    }

    [Fact]
    public void GetNode_VerticeInvalido_LanzaArgumentOutOfRangeException()
    {
        WeightedGraph graph = new(3);

        Assert.Throws<ArgumentOutOfRangeException>(() => graph.GetNode(5));
    }

    [Fact]
    public void GetAdjacencyHead_VerticeSinAristas_DevuelveNull()
    {
        WeightedGraph graph = new(3);

        Assert.Null(graph.GetAdjacencyHead(0));
    }

    [Fact]
    public void AddEdge_EsDirigida()
    {
        WeightedGraph graph = new(2);
        graph.AddEdge(0, 1, 5);

        Assert.NotNull(graph.GetAdjacencyHead(0));
        Assert.Null(graph.GetAdjacencyHead(1));
    }

    [Fact]
    public void AddEdge_LaUltimaAristaQuedaAlInicioDeLaLista()
    {
        WeightedGraph graph = new(3);
        graph.AddEdge(0, 1, 5);
        graph.AddEdge(0, 2, 7);

        RoadEdge? head = graph.GetAdjacencyHead(0);

        Assert.NotNull(head);
        Assert.Equal(2, head!.Destination);
        Assert.Equal(7, head.Weight);
        Assert.Equal(1, head.Next!.Destination);
        Assert.Null(head.Next.Next);
    }

    [Fact]
    public void GetNode_DevuelveElNodoRegistrado()
    {
        WeightedGraph graph = new(2);
        LogisticsNode node = new(1, "Punto A", LogisticsNodeType.DeliveryPoint);
        graph.AddNode(node);

        Assert.Same(node, graph.GetNode(1));
        Assert.Equal(2, graph.VertexCount);
    }
}
