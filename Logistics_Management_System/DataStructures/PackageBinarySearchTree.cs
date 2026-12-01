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
    /// Implementación iterativa para evitar desbordamiento de pila con lotes grandes.
    /// Las guías duplicadas se ignoran y no modifican <see cref="Count"/>.
    /// </remarks>
    public void Insert(Package package)
    {
        if (_root is null)
        {
            _root = new BstNode(package);
            _count++;
            return;
        }

        BstNode? current = _root;
        BstNode  parent  = _root;
        int      cmp     = 0;

        while (current is not null)
        {
            parent = current;
            cmp = string.Compare(package.TrackingNumber,
                                 current.Package.TrackingNumber,
                                 StringComparison.Ordinal);

            if      (cmp < 0) current = current.Left;
            else if (cmp > 0) current = current.Right;
            else              return; // Duplicado: se ignora para mantener unicidad de guía
        }

        BstNode newNode = new(package);
        if (cmp < 0) parent.Left  = newNode;
        else         parent.Right = newNode;

        _count++;
    }

    /// <inheritdoc/>
    /// <remarks>Complejidad: O(log n) promedio. Implementación iterativa.</remarks>
    public Package? Search(string trackingNumber)
    {
        BstNode? current = _root;
        while (current is not null)
        {
            int cmp = string.Compare(trackingNumber,
                                     current.Package.TrackingNumber,
                                     StringComparison.Ordinal);

            if      (cmp < 0) current = current.Left;
            else if (cmp > 0) current = current.Right;
            else              return current.Package;
        }
        return null;
    }

    /// <inheritdoc/>
    /// <remarks>
    /// Eliminación iterativa en los tres casos:
    /// 1. Nodo hoja: se elimina directamente.
    /// 2. Un solo hijo: el padre adopta al nieto.
    /// 3. Dos hijos: se reemplaza con el sucesor In-Order (mínimo del subárbol derecho).
    /// Complejidad: O(log n) promedio.
    /// </remarks>
    public bool Delete(string trackingNumber)
    {
        BstNode? parent      = null;
        BstNode? current     = _root;
        bool     isLeftChild = false;

        while (current is not null)
        {
            int cmp = string.Compare(trackingNumber,
                                     current.Package.TrackingNumber,
                                     StringComparison.Ordinal);

            if (cmp == 0)
                break;

            parent      = current;
            isLeftChild = cmp < 0;
            current     = isLeftChild ? current.Left : current.Right;
        }

        if (current is null)
            return false;

        // Caso 3: dos hijos → reemplazar con el sucesor In-Order y eliminar dicho sucesor
        if (current.Left is not null && current.Right is not null)
        {
            BstNode successorParent = current;
            BstNode successor       = current.Right;
            bool    succIsLeft      = false;

            while (successor.Left is not null)
            {
                successorParent = successor;
                successor       = successor.Left;
                succIsLeft      = true;
            }

            current.Package = successor.Package;
            current         = successor;
            parent          = successorParent;
            isLeftChild     = succIsLeft;
        }

        // Caso 1 y Caso 2: current tiene a lo sumo un hijo
        BstNode? replacement = current.Left ?? current.Right;
        current.Left  = default!;
        current.Right = default!;

        if (parent is null)
            _root = replacement;
        else if (isLeftChild)
            parent.Left = replacement;
        else
            parent.Right = replacement;

        _count--;
        return true;
    }

    /// <inheritdoc/>
    /// <remarks>
    /// Recorrido In-Order iterativo (Izquierda → Raíz → Derecha) usando pila propia.
    /// Complejidad: O(n).
    /// </remarks>
    public Package[] GetAllInOrder()
    {
        Package[] result = new Package[_count];
        if (_root is null)
            return result;

        LinkedAuditStack<BstNode> stack   = new();
        BstNode?                  current = _root;
        int                       index   = 0;

        while (current is not null || !stack.IsEmpty)
        {
            while (current is not null)
            {
                stack.Push(current);
                current = current.Left;
            }

            current = stack.Pop();
            result[index++] = current.Package;
            current = current.Right;
        }

        return result;
    }
}