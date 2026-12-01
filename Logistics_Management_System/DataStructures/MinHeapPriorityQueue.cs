using Logistics_Management_System.Domain.Interfaces;

namespace Logistics_Management_System.DataStructures;

/// <summary>
/// Cola de prioridad mínima implementada sobre un Min-Heap binario con arreglo dinámico propio.
/// NO usa System.Collections.Generic. El elemento con menor clave se extrae primero.
/// </summary>
/// <typeparam name="T">Tipo de elemento almacenado.</typeparam>
public sealed class MinHeapPriorityQueue<T> : IPriorityQueue<T>
{
    private struct HeapNode
    {
        public T Item;
        public double Priority;

        public HeapNode(T item, double priority)
        {
            Item = item;
            Priority = priority;
        }
    }

    private HeapNode[] _heap;
    private int _count;

    /// <summary>
    /// Inicializa el heap con la capacidad inicial indicada (por defecto 16).
    /// </summary>
    public MinHeapPriorityQueue(int initialCapacity = 16)
    {
        if (initialCapacity < 1)
            throw new ArgumentOutOfRangeException(nameof(initialCapacity),
                "La capacidad inicial debe ser al menos 1.");
        _heap = new HeapNode[initialCapacity];
        _count = 0;
    }

    /// <inheritdoc/>
    public int Count => _count;

    /// <inheritdoc/>
    public bool IsEmpty => _count == 0;

    /// <inheritdoc/>
    /// <remarks>Complejidad: O(log n) amortizado.</remarks>
    public void Enqueue(T item, double priority)
    {
        if (_count == _heap.Length)
            Resize();

        _heap[_count] = new HeapNode(item, priority);
        SiftUp(_count);
        _count++;
    }

    /// <inheritdoc/>
    /// <remarks>Complejidad: O(log n).</remarks>
    public T Dequeue()
    {
        if (IsEmpty)
            throw new InvalidOperationException("La cola de prioridad está vacía.");

        T minItem = _heap[0].Item;

        // Mover la última hoja a la raíz y hacer sift-down
        _count--;
        _heap[0] = _heap[_count];

        // Nulificar la referencia huérfana para evitar retención en el Managed Heap
        _heap[_count] = default!;

        if (_count > 0)
            SiftDown(0);

        return minItem;
    }

    /// <inheritdoc/>
    public T Peek()
    {
        if (IsEmpty)
            throw new InvalidOperationException("La cola de prioridad está vacía.");
        return _heap[0].Item;
    }

    /// <summary>
    /// Flota el nodo en la posición <paramref name="index"/> hacia la raíz
    /// mientras su prioridad sea menor que la de su padre.
    /// </summary>
    private void SiftUp(int index)
    {
        while (index > 0)
        {
            int parent = (index - 1) / 2;
            if (_heap[index].Priority < _heap[parent].Priority)
            {
                HeapNode temp = _heap[index];
                _heap[index] = _heap[parent];
                _heap[parent] = temp;
                index = parent;
            }
            else
            {
                break;
            }
        }
    }

    /// <summary>
    /// Hunde el nodo en la posición <paramref name="index"/> hacia las hojas
    /// mientras sea mayor que alguno de sus hijos.
    /// </summary>
    private void SiftDown(int index)
    {
        while (true)
        {
            int left = 2 * index + 1;
            int right = 2 * index + 2;
            int smallest = index;

            if (left < _count && _heap[left].Priority < _heap[smallest].Priority) smallest = left;
            if (right < _count && _heap[right].Priority < _heap[smallest].Priority) smallest = right;

            if (smallest == index) break;

            HeapNode temp = _heap[index];
            _heap[index] = _heap[smallest];
            _heap[smallest] = temp;
            index = smallest;
        }
    }

    /// <summary>
    /// Duplica la capacidad interna del arreglo del heap.
    /// </summary>
    private void Resize()
    {
        HeapNode[] expanded = new HeapNode[_heap.Length * 2];
        for (int i = 0; i < _count; i++)
            expanded[i] = _heap[i];
        _heap = expanded;
    }
}