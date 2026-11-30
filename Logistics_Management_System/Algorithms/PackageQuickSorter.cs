using Logistics_Management_System.Domain.Entities;
using Logistics_Management_System.Domain.Enums;

namespace Logistics_Management_System.Algorithms;

/// <summary>
/// Ordena arreglos de <see cref="Package"/> usando QuickSort in-place.
/// Complejidad promedio: O(n log n). No usa Array.Sort() ni colecciones nativas.
/// </summary>
public sealed class PackageQuickSorter
{
    public enum SortCriteria
    {
        WeightAscending,
        PostalCodeAscending,
        PriorityAscending
    }

    // ── Métodos públicos ─────────────────────────────────────────────────────

    /// <summary>
    /// Ordena el arreglo <paramref name="packages"/> in-place con QuickSort
    /// usando el criterio indicado.
    /// </summary>
    /// <param name="packages">Arreglo a ordenar (se modifica directamente).</param>
    /// <param name="criteria">Criterio de ordenamiento.</param>
    public void Sort(Package[] packages, SortCriteria criteria)
    {
        if (packages is null || packages.Length < 2) return;
        QuickSort(packages, 0, packages.Length - 1, criteria);
    }
    /// <summary>
    /// QuickSort recursivo in-place. Estrategia de pivote: último elemento del subarreglo.
    /// </summary>
    private void QuickSort(Package[] arr, int low, int high, SortCriteria criteria)
    {
        if (low >= high) return;

        int pivotIndex = Partition(arr, low, high, criteria);
        QuickSort(arr, low,          pivotIndex - 1, criteria);
        QuickSort(arr, pivotIndex + 1, high,         criteria);
    }

    /// <summary>
    /// Particiona el subarreglo usando el último elemento como pivote.
    /// Devuelve el índice final del pivote.
    /// </summary>
    private int Partition(Package[] arr, int low, int high, SortCriteria criteria)
    {
        Package pivot = arr[high];
        int     i     = low - 1;

        for (int j = low; j < high; j++)
        {
            if (Compare(arr[j], pivot, criteria) <= 0)
            {
                i++;
                Swap(arr, i, j);
            }
        }

        Swap(arr, i + 1, high);
        return i + 1;
    }

    /// <summary>
    /// Compara dos paquetes según el criterio de ordenamiento seleccionado.
    /// </summary>
    /// <returns>Negativo si a &lt; b, 0 si a == b, positivo si a &gt; b.</returns>
    private int Compare(Package a, Package b, SortCriteria criteria)
    {
        return criteria switch
        {
            SortCriteria.WeightAscending =>
                a.WeightKg.CompareTo(b.WeightKg),

            SortCriteria.PostalCodeAscending =>
                string.Compare(a.DestinationPostalCode, b.DestinationPostalCode,
                               StringComparison.Ordinal),

            SortCriteria.PriorityAscending =>
                ((int)a.Priority).CompareTo((int)b.Priority),

            _ => 0
        };
    }

    /// <summary>
    /// Intercambia dos elementos del arreglo.
    /// </summary>
    private static void Swap(Package[] arr, int i, int j)
    {
        Package temp = arr[i];
        arr[i]       = arr[j];
        arr[j]       = temp;
    }
}
