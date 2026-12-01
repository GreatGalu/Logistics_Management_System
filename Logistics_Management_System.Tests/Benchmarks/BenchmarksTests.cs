using System.Globalization;
using Logistics_Management_System.Benchmarks;
using Logistics_Management_System.Domain.Entities;

namespace Logistics_Management_System.Tests.Benchmarks;

public class BenchmarksTests
{
    [Fact]
    public void RandomPackageGenerator_Generate_CantidadNegativa_LanzaArgumentOutOfRangeException()
    {
        RandomPackageGenerator generator = new();

        Assert.Throws<ArgumentOutOfRangeException>(() => generator.Generate(-1));
    }

    [Fact]
    public void RandomPackageGenerator_Generate_10k_ProduceGuiasUnicasMezcladas()
    {
        RandomPackageGenerator generator = new();
        Package[] packages = generator.Generate(RandomPackageGenerator.SizeSmall);

        Assert.Equal(RandomPackageGenerator.SizeSmall, packages.Length);

        HashSet<string> seen = new(packages.Length);
        bool anyOutOfOrder = false;
        for (int i = 0; i < packages.Length; i++)
        {
            Assert.True(seen.Add(packages[i].TrackingNumber));
            if (i > 0 && string.CompareOrdinal(packages[i - 1].TrackingNumber, packages[i].TrackingNumber) > 0)
                anyOutOfOrder = true;
        }

        Assert.True(anyOutOfOrder);
    }

    [Fact]
    public void PerformanceBenchmarkRunner_RunAll_Completa10k50k100kSinDesbordamiento()
    {
        PerformanceBenchmarkRunner runner = new();
        PerformanceBenchmarkRunner.BenchmarkResult[] results = runner.RunAll();

        Assert.Equal(6, results.Length);
        Assert.Equal(RandomPackageGenerator.SizeSmall,  results[0].RecordCount);
        Assert.Equal(RandomPackageGenerator.SizeSmall,  results[1].RecordCount);
        Assert.Equal(RandomPackageGenerator.SizeMedium, results[2].RecordCount);
        Assert.Equal(RandomPackageGenerator.SizeMedium, results[3].RecordCount);
        Assert.Equal(RandomPackageGenerator.SizeLarge,  results[4].RecordCount);
        Assert.Equal(RandomPackageGenerator.SizeLarge,  results[5].RecordCount);

        foreach (var result in results)
        {
            Assert.True(result.WallClockMs >= 0);
            Assert.True(result.CpuTimeMs >= 0);
        }
    }

    [Fact]
    public void CsvBenchmarkExporter_Export_UsaPuntoDecimalInvarianteEnCulturaConComa()
    {
        CultureInfo previousCulture = CultureInfo.CurrentCulture;
        string tempFile = Path.Combine(Path.GetTempPath(), $"bench_test_{Guid.NewGuid():N}.csv");

        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("es-ES");

            PerformanceBenchmarkRunner runner = new();
            var results = new[] { runner.RunAll()[0] };

            CsvBenchmarkExporter exporter = new();
            exporter.Export(results, tempFile);

            string[] lines = File.ReadAllLines(tempFile);
            Assert.Equal(2, lines.Length);
            Assert.Equal("Prueba,Registros,Tiempo Real (ms),Tiempo CPU (ms),Fecha", lines[0]);

            // Debe tener exactamente 5 columnas separadas por coma (4 comas)
            int commaCount = lines[1].Count(c => c == ',');
            Assert.Equal(4, commaCount);
        }
        finally
        {
            CultureInfo.CurrentCulture = previousCulture;
            if (File.Exists(tempFile))
                File.Delete(tempFile);
        }
    }
}
