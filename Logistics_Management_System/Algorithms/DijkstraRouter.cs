using Logistics_Management_System.DataStructures;
using Logistics_Management_System.Domain.Interfaces;

namespace Logistics_Management_System.Algorithms;

/// <summary>
/// Implementa el algoritmo de Dijkstra para calcular los caminos mínimos
/// desde un vértice fuente hacia todos los demás vértices del grafo.
/// Usa <see cref="MinHeapPriorityQueue{T}"/> como cola de prioridad propia.
/// NO usa System.Collections.Generic ni System.Linq.
/// </summary>
public sealed class DijkstraRouter
{
    private readonly IGraph _graph;
    public DijkstraRouter(IGraph graph)
    {
        _graph = graph;
    }
    public sealed class DijkstraResult
    {
        /// <summary>
        /// Distancias mínimas desde el vértice fuente.
        /// <c>distances[v]</c> contiene la distancia mínima al vértice v.
        /// </summary>
        public double[] Distances { get; }

        /// <summary>
        /// Arreglo de predecesores para reconstruir la ruta.
        /// <c>predecessors[v]</c> contiene el vértice anterior en la ruta mínima hacia v,
        /// o -1 si no hay ruta.
        /// </summary>
        public int[] Predecessors { get; }

        public int Source { get; }

        internal DijkstraResult(double[] distances, int[] predecessors, int source)
        {
            Distances    = distances;
            Predecessors = predecessors;
            Source       = source;
        }
    }

    /// <summary>
    /// Ejecuta Dijkstra desde el vértice <paramref name="source"/> y devuelve
    /// las distancias mínimas y el arreglo de predecesores.
    /// Complejidad: O((V + E) log V) con la cola de prioridad de Min-Heap.
    /// </summary>
    /// <param name="source">Índice del vértice de origen.</param>
    /// <returns>Resultado con distancias y predecesores.</returns>
    public DijkstraResult ComputeShortestPaths(int source)
    {
        int      n            = _graph.VertexCount;
        double[] distances    = new double[n];
        int[]    predecessors = new int[n];
        bool[]   visited      = new bool[n];

        // Inicialización: distancias en infinito, predecesores en -1
        for (int i = 0; i < n; i++)
        {
            distances[i]    = double.MaxValue;
            predecessors[i] = -1;              
            visited[i]      = false;
        }

        distances[source] = 0;

        // Cola de prioridad: (distancia, vértice)
        MinHeapPriorityQueue<int> pq = new(n);
        pq.Enqueue(source, 0);

        while (!pq.IsEmpty)
        {
            int u = pq.Dequeue(); // Extraer el vértice con menor distancia tentativa

            if (visited[u]) continue; // Saltear si ya fue procesado definitivamente
            visited[u] = true;
            var edge = _graph.GetAdjacencyHead(u);
            while (edge is not null)
            {
                int    v         = edge.Destination;
                double newDist   = distances[u] + edge.Weight;

                if (!visited[v] && newDist < distances[v])
                {
                    distances[v]    = newDist;
                    predecessors[v] = u;
                    pq.Enqueue(v, newDist); // Encolar con la distancia actualizada
                }

                edge = edge.Next; // Avanzar por la lista de adyacencia
            }
        }

        return new DijkstraResult(distances, predecessors, source);
    }
}
