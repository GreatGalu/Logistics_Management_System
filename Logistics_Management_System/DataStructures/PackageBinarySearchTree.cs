using Logistics_Management_System.Domain.Entities;
using Logistics_Management_System.Domain.Interfaces;

namespace Logistics_Management_System.DataStructures;

/// <summary>
/// Árbol Binario de Búsqueda (ABB) que indexa <see cref="Package"/> por su
/// <see cref="Package.TrackingNumber"/> (comparación lexicográfica).
/// Implementa búsqueda O(log n) promedio, recorrido In-Order y eliminación
/// en los tres casos clásicos (hoja, un hijo, dos hijos con sucesor In-Order).
/// NO usa System.Collections.Generic.
/// </summary>
public sealed class PackageBinarySearchTree : IPackageIndex
{
    private sealed class BstNode
    {
        public Package  Package;
        public BstNode? Left;
        public BstNode? Right;

        public BstNode(Package package)
        {
            Package = package;
            Left    = null;
            Right   = null;
        }
    }

    private BstNode? _root;
    private int      _count;

    /// <inheritdoc/>
    public int Count => _count;

    /// <inheritdoc/>
    /// <remarks>
    /// Complejidad: O(log n) promedio, O(n) peor caso (árbol degenerado).
    /// Las guías duplicadas se ignoran y no modifican <see cref="Count"/>.
    /// </remarks>
    public void Insert(Package package)
    {
        if (SearchRecursive(_root, package.TrackingNumber) is not null)
            return;

        _root = InsertRecursive(_root, package);
        _count++;
    }

    /// <inheritdoc/>
    /// <remarks>Complejidad: O(log n) promedio.</remarks>
    public Package? Search(string trackingNumber)
    {
        BstNode? node = SearchRecursive(_root, trackingNumber);
        return node?.Package;
    }

    /// <inheritdoc/>
    /// <remarks>
    /// Eliminación en los tres casos:
    /// 1. Nodo hoja: se elimina directamente.
    /// 2. Un solo hijo: el padre adopta al nieto.
    /// 3. Dos hijos: se reemplaza con el sucesor In-Order (mínimo del subárbol derecho).
    /// Complejidad: O(log n) promedio.
    /// </remarks>
    public bool Delete(string trackingNumber)
    {
        bool found  = false;
        _root       = DeleteRecursive(_root, trackingNumber, ref found);
        if (found) _count--;
        return found;
    }

    /// <inheritdoc/>
    /// <remarks>Recorrido In-Order: Izquierda → Raíz → Derecha. Complejidad: O(n).</remarks>
    public Package[] GetAllInOrder()
    {
        Package[] result = new Package[_count];
        int       index  = 0;
        InOrderTraversal(_root, result, ref index);
        return result;
    }

    private BstNode? InsertRecursive(BstNode? node, Package package)
    {
        if (node is null)
            return new BstNode(package);

        int cmp = string.Compare(package.TrackingNumber,
                                 node.Package.TrackingNumber,
                                 StringComparison.Ordinal);

        if      (cmp < 0) node.Left  = InsertRecursive(node.Left,  package);
        else if (cmp > 0) node.Right = InsertRecursive(node.Right, package);
        // Si cmp == 0 (duplicado), se ignora la inserción para mantener unicidad de guía

        return node;
    }

    private BstNode? SearchRecursive(BstNode? node, string trackingNumber)
    {
        if (node is null) return null;

        int cmp = string.Compare(trackingNumber,
                                 node.Package.TrackingNumber,
                                 StringComparison.Ordinal);

        if      (cmp < 0) return SearchRecursive(node.Left,  trackingNumber);
        else if (cmp > 0) return SearchRecursive(node.Right, trackingNumber);
        else              return node;
    }

    private BstNode? DeleteRecursive(BstNode? node, string trackingNumber, ref bool found)
    {
        if (node is null) return null;

        int cmp = string.Compare(trackingNumber,
                                 node.Package.TrackingNumber,
                                 StringComparison.Ordinal);

        if (cmp < 0)
        {
            node.Left  = DeleteRecursive(node.Left,  trackingNumber, ref found);
        }
        else if (cmp > 0)
        {
            node.Right = DeleteRecursive(node.Right, trackingNumber, ref found);
        }
        else
        {
            found = true;

            if (node.Left is null && node.Right is null)
            {
                // Caso 1: nodo hoja
                return null;
            }
            else if (node.Left is null)
            {
                // Caso 2a: solo tiene hijo derecho
                BstNode right = node.Right!;
                node.Right    = default!; // Nulificar referencia huérfana
                return right;
            }
            else if (node.Right is null)
            {
                // Caso 2b: solo tiene hijo izquierdo
                BstNode left = node.Left!;
                node.Left    = default!; // Nulificar referencia huérfana
                return left;
            }
            else
            {
                // Caso 3: dos hijos, se reemplaza con el sucesor In-Order
                BstNode successor        = FindMinimum(node.Right);
                node.Package             = successor.Package;
                bool   dummyFound        = false;
                node.Right               = DeleteRecursive(node.Right,
                                                           successor.Package.TrackingNumber,
                                                           ref dummyFound);
            }
        }

        return node;
    }

    /// <summary>
    /// Encuentra el nodo con el menor TrackingNumber en el subárbol dado (el más a la izquierda).
    /// </summary>
    private BstNode FindMinimum(BstNode node)
    {
        while (node.Left is not null)
            node = node.Left;
        return node;
    }

    /// <summary>
    /// Recorrido In-Order recursivo que llena el arreglo <paramref name="result"/>.
    /// </summary>
    private void InOrderTraversal(BstNode? node, Package[] result, ref int index)
    {
        if (node is null) return;
        InOrderTraversal(node.Left,  result, ref index);
        result[index++] = node.Package;
        InOrderTraversal(node.Right, result, ref index);
    }
}