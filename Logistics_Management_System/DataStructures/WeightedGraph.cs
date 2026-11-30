using Logistics_Management_System.Domain.Entities;
using Logistics_Management_System.Domain.Interfaces;

namespace Logistics_Management_System.DataStructures;

/// <summary>
/// Grafo dirigido y ponderado implementado con arreglo de listas de adyacencia enlazadas.
/// Cada vértice mantiene una lista enlazada de <see cref="RoadEdge"/> como cabecera.
/// NO usa System.Collections.Generic.
/// </summary>
public sealed class WeightedGraph : IGraph
{

    private readonly LogisticsNode[] _nodes;
    private readonly RoadEdge?[] _adjacencyList; 


    /// <summary>
    /// Crea un grafo con capacidad fija para <paramref name="vertexCount"/> vértices.
    /// Los nodos deben registrarse con <see cref="AddNode"/> antes de agregar aristas.
    /// </summary>
    /// <param name="vertexCount">Número total de vértices del grafo.</param>
    public WeightedGraph(int vertexCount)
    {
        VertexCount = vertexCount;
        _nodes = new LogisticsNode[vertexCount];
        _adjacencyList = new RoadEdge?[vertexCount];
    }
    public int VertexCount { get; }
    public void AddNode(LogisticsNode node)
    {
        if (node.NodeId < 0 || node.NodeId >= VertexCount)
            throw new ArgumentOutOfRangeException(nameof(node),
                $"El NodeId {node.NodeId} está fuera del rango [0, {VertexCount - 1}].");
        _nodes[node.NodeId] = node;
    }

    public void AddEdge(int from, int to, double weight)
    {
        ValidateVertex(from, nameof(from));
        ValidateVertex(to, nameof(to));

        RoadEdge newEdge = new(to, weight)
        {
            Next = _adjacencyList[from] 
        };
        _adjacencyList[from] = newEdge;
    }
    public RoadEdge? GetAdjacencyHead(int vertex)
    {
        ValidateVertex(vertex, nameof(vertex));
        return _adjacencyList[vertex];
    }
    public LogisticsNode GetNode(int vertex)
    {
        ValidateVertex(vertex, nameof(vertex));
        return _nodes[vertex];
    }
    private void ValidateVertex(int vertex, string paramName)
    {
        if (vertex < 0 || vertex >= VertexCount)
            throw new ArgumentOutOfRangeException(paramName,
                $"El vértice {vertex} está fuera del rango [0, {VertexCount - 1}].");
    }
}
