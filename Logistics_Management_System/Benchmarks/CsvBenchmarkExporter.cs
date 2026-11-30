using System.Text;
using static Logistics_Management_System.Benchmarks.PerformanceBenchmarkRunner;

namespace Logistics_Management_System.Benchmarks;

/// <summary>
/// Exporta los resultados de un banco de pruebas a un archivo CSV estructurado.
/// Responsabilidad única: solo escribe el archivo, no ejecuta ni mide nada.
/// </summary>
public sealed class CsvBenchmarkExporter
{
    private const string CsvHeader =
        "Prueba,Registros,Tiempo Real (ms),Tiempo CPU (ms),Fecha";
    /// <summary>
    /// Serializa los resultados del benchmark en formato CSV y guarda el archivo
    /// en la ruta indicada. Si el archivo ya existe, lo sobreescribe.
    /// </summary>
    /// <param name="results">Arreglo de resultados a exportar.</param>
    /// <param name="filePath">Ruta completa del archivo CSV de salida.</param>
    /// <exception cref="IOException">Si ocurre un error al escribir el archivo.</exception>
    public void Export(BenchmarkResult[] results, string filePath)
    {
        StringBuilder sb        = new();
        string        timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        sb.AppendLine(CsvHeader);
        for (int i = 0; i < results.Length; i++)
        {
            BenchmarkResult r = results[i];
            sb.AppendLine(
                $"\"{r.TestName}\"," +
                $"{r.RecordCount}," +
                $"{r.WallClockMs:F4}," +
                $"{r.CpuTimeMs:F4}," +
                $"\"{timestamp}\""
            );
        }
        File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);
    }

    /// <summary>
    /// Genera un nombre de archivo CSV con la fecha y hora actuales
    /// para facilitar el versionado de los resultados.
    /// </summary>
    /// <returns>Nombre de archivo con formato "benchmark_YYYYMMDD_HHmmss.csv".</returns>
    public string GenerateFileName() =>
        $"benchmark_{DateTime.Now:yyyyMMdd_HHmmss}.csv";
}
