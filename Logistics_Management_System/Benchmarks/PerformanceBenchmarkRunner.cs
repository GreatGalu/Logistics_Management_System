using Logistics_Management_System.Algorithms;
using Logistics_Management_System.DataStructures;
using Logistics_Management_System.Domain.Entities;

namespace Logistics_Management_System.Benchmarks;

/// <summary>
/// Ejecuta y mide el rendimiento de los algoritmos de ordenamiento y búsqueda
/// sobre los arreglos generados por <see cref="RandomPackageGenerator"/>.
/// Incluye calentamiento (warm-up) del JIT y mide tanto tiempo real (wall-clock)
/// como tiempo de CPU usando <see cref="Stopwatch"/> y
/// <see cref="Process.GetCurrentProcess()"/>.
/// </summary>
public sealed class PerformanceBenchmarkRunner
{

    /// <summary>
    /// Resultado de un benchmark individual.
    /// </summary>
    public sealed class BenchmarkResult
    {
        public string   TestName          { get; }
        public int      RecordCount       { get; }
        public double   WallClockMs       { get; }
        public double   CpuTimeMs         { get; }

        internal BenchmarkResult(string testName, int recordCount,
                                 double wallClockMs, double cpuTimeMs)
        {
            TestName    = testName;
            RecordCount = recordCount;
            WallClockMs = wallClockMs;
            CpuTimeMs   = cpuTimeMs;
        }
        public override string ToString() =>
            $"{TestName} | {RecordCount:N0} reg | Tiempo: {WallClockMs:F2} ms | CPU: {CpuTimeMs:F2} ms";
    }
    private readonly RandomPackageGenerator _generator = new();
    private readonly PackageQuickSorter     _sorter    = new();
    /// <summary>
    /// Ejecuta el banco de pruebas completo sobre los tres tamaños de datos definidos
    /// (10k, 50k, 100k) y devuelve los resultados como arreglo.
    /// Realiza calentamiento del JIT antes de las mediciones reales.
    /// </summary>
    /// <returns>Arreglo con todos los resultados del benchmark.</returns>
    public BenchmarkResult[] RunAll()
    {
        WarmUpJit();

        int[] sizes = { RandomPackageGenerator.SizeSmall,
                         RandomPackageGenerator.SizeMedium,
                         RandomPackageGenerator.SizeLarge };
        BenchmarkResult[] results = new BenchmarkResult[sizes.Length * 2];
        int               index   = 0;

        for (int s = 0; s < sizes.Length; s++)
        {
            int      count    = sizes[s];
            Package[] packages = _generator.Generate(count);
            Package[] sortCopy = CopyArray(packages, count);
            results[index++] = Measure(
                $"QuickSort (Peso)",
                count,
                () => _sorter.Sort(sortCopy, PackageQuickSorter.SortCriteria.WeightAscending)
            );
            results[index++] = Measure(
                $"ABB Insert+Search",
                count,
                () =>
                {
                    PackageBinarySearchTree bst = new();
                    for (int i = 0; i < count; i++)
                        bst.Insert(packages[i]);
                    int step = Math.Max(1, count / 100);
                    for (int i = 0; i < count; i += step)
                        bst.Search(packages[i].TrackingNumber);
                }
            );
        }

        return results;
    }
    /// <summary>
    /// Mide el tiempo real y de CPU de la acción indicada.
    /// </summary>
    private BenchmarkResult Measure(string testName, int recordCount, Action action)
    {
        Process   proc         = Process.GetCurrentProcess();
        proc.Refresh();
        TimeSpan  cpuBefore    = proc.TotalProcessorTime;
        Stopwatch sw           = Stopwatch.StartNew();

        action();

        sw.Stop();
        proc.Refresh();
        TimeSpan cpuAfter = proc.TotalProcessorTime;

        double wallMs = sw.Elapsed.TotalMilliseconds;
        double cpuMs  = (cpuAfter - cpuBefore).TotalMilliseconds;

        return new BenchmarkResult(testName, recordCount, wallMs, cpuMs);
    }

    /// <summary>
    /// Calentamiento del JIT: ejecuta operaciones sobre un conjunto pequeño
    /// para que el compilador JIT ya haya compilado todos los métodos críticos.
    /// </summary>
    private void WarmUpJit()
    {
        Package[] warmup = _generator.Generate(100);
        _sorter.Sort(warmup, PackageQuickSorter.SortCriteria.WeightAscending);

        PackageBinarySearchTree bst = new();
        for (int i = 0; i < warmup.Length; i++)
            bst.Insert(warmup[i]);
        bst.Search("TRK-0000000050");
    }
    private Package[] CopyArray(Package[] source, int count)
    {
        Package[] copy = new Package[count];
        for (int i = 0; i < count; i++)
            copy[i] = source[i];
        return copy;
    }
}
