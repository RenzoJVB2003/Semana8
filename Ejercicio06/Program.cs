using System;

class Ejercicio6
{
    static double CalcularCostoAgua(double m3)
    {
        double costo;

        if (m3 <= 20)
            costo = m3 * 1.80;
        else
            costo = 20 * 1.80 + (m3 - 20) * 2.50;

        return costo;
    }

    static void MostrarRecibo(double m3, double costo)
    {
        Console.WriteLine($"Consumo: {m3} m³");
        Console.WriteLine($"Costo total: S/{costo:F2}");
    }

    static void Main()
    {
        Console.Write("Ingrese el consumo en m³: ");
        double m3 = double.Parse(Console.ReadLine());

        double costo = CalcularCostoAgua(m3);
        MostrarRecibo(m3, costo);
    }
}
