using Logistics_Management_System.Domain.Entities;
namespace Logistics_Management_System.Domain.Interfaces;
public interface IGraph
{
    int VertexCount { get; }
    void AddNode(LogisticsNode node);

    /// <summary>
    /// Agrega una arista dirigida y ponderada entre dos vértices.
    /// </summary>
    /// <param name="from">Índice del vértice de origen.</param>
    /// <param name="to">Índice del vértice de destino.</param>
    /// <param name="weight">Peso (costo) de la arista.</param>
    void AddEdge(int from, int to, double weight);

    /// <summary>
    /// Devuelve la primera arista de la lista de adyacencia del vértice indicado.
    /// </summary>
    RoadEdge? GetAdjacencyHead(int vertex);

    /// <summary>
    /// Obtiene el nodo logístico por su índice de vértice.
    /// </summary>
    LogisticsNode GetNode(int vertex);
}
