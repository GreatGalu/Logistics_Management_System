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
    /// QuickSort in-place. Estrategia de pivote: mediana de tres (izquierda, centro y derecha).
    /// </summary>
    private void QuickSort(Package[] arr, int low, int high, SortCriteria criteria)
    {
        while (low < high)
        {
            PlaceMedianOfThreePivot(arr, low, high, criteria);
            int pivotIndex = Partition(arr, low, high, criteria);

            // Recursión sobre el subarreglo más pequeño para acotar la pila a O(log n)
            if (pivotIndex - low < high - pivotIndex)
            {
                QuickSort(arr, low, pivotIndex - 1, criteria);
                low = pivotIndex + 1;
            }
            else
            {
                QuickSort(arr, pivotIndex + 1, high, criteria);
                high = pivotIndex - 1;
            }
        }
    }

    /// <summary>
    /// Compara los elementos izquierdo (<paramref name="low"/>), central y derecho (<paramref name="high"/>),
    /// los ordena entre sí y coloca la mediana en <paramref name="high"/> como pivote antes de particionar.
    /// </summary>
    private void PlaceMedianOfThreePivot(Package[] arr, int low, int high, SortCriteria criteria)
    {
        int mid = low + (high - low) / 2;

        if (Compare(arr[mid], arr[low], criteria) < 0)
            Swap(arr, low, mid);

        if (Compare(arr[high], arr[low], criteria) < 0)
            Swap(arr, low, high);

        if (Compare(arr[high], arr[mid], criteria) < 0)
            Swap(arr, mid, high);

        // En este punto arr[low] <= arr[mid] <= arr[high]; la mediana está en mid.
        // Se mueve a high para que Partition la utilice como pivote.
        Swap(arr, mid, high);
    }

    /// <summary>
    /// Particiona el subarreglo usando el elemento en <paramref name="high"/> (la mediana) como pivote.
    /// Devuelve el índice final del pivote.
    /// </summary>
    private int Partition(Package[] arr, int low, int high, SortCriteria criteria)
    {
        Package pivot = arr[high];
        int i = low - 1;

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
        arr[i] = arr[j];
        arr[j] = temp;
    }
}