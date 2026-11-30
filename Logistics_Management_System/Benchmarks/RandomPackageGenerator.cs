using Logistics_Management_System.Domain.Entities;
using Logistics_Management_System.Domain.Enums;

namespace Logistics_Management_System.Benchmarks;

/// <summary>
/// Genera arreglos de <see cref="Package"/> con datos aleatorios para pruebas de rendimiento.
/// Soporta volúmenes de 10,000, 50,000 y 100,000 registros.
/// NO usa System.Collections.Generic ni System.Linq.
/// </summary>
public sealed class RandomPackageGenerator
{
    private static readonly Random _rng = new(42);

    private static readonly string[] _descriptions =
    {
        "Electrónica", "Ropa", "Libros", "Herramientas", "Juguetes",
        "Alimentos", "Medicamentos", "Papelería", "Muebles", "Deportes"
    };
    public const int SizeSmall  = 10_000;
    public const int SizeMedium = 50_000;
    public const int SizeLarge  = 100_000;

    /// <summary>
    /// Genera un arreglo de <paramref name="count"/> paquetes con datos aleatorios.
    /// Los números de guía son únicos con formato "TRK-XXXXXXXXXX".
    /// </summary>
    /// <param name="count">Cantidad de paquetes a generar.</param>
    /// <returns>Arreglo de paquetes generados.</returns>
    public Package[] Generate(int count)
    {
        Package[] packages = new Package[count];

        for (int i = 0; i < count; i++)
        {
            // Número de guía único: prefijo TRK + número de índice con relleno cero
            string trackingNumber = $"TRK-{i:D10}";

            // Descripción aleatoria de las categorías disponibles
            string description = _descriptions[_rng.Next(_descriptions.Length)];

            // Peso entre 0.1 y 50 kg con un decimal
            double weightKg = Math.Round(0.1 + _rng.NextDouble() * 49.9, 1);

            // Código postal de 5 dígitos aleatorio
            string postalCode = _rng.Next(10000, 99999).ToString();

            // Prioridad: Express (1) o Standard (2) aleatoriamente
            ShipmentPriority priority = _rng.Next(2) == 0
                ? ShipmentPriority.Express
                : ShipmentPriority.Standard;

            packages[i] = new Package(trackingNumber, description, weightKg, postalCode, priority);
        }

        return packages;
    }
}
