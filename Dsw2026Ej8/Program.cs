using System;

namespace Dsw2026Ej8;
using Dsw2026Ej8.Problema1;

internal class Program
{
    static void Main(string[] args)
    {
        // PROBLEMA 1
        ProductHelper productHelper = new ProductHelper();

        string etiqueta = productHelper.ObtenerEtiquetaProducto(
            1001,
            "Teclado mecánico",
            25000m);

        Console.WriteLine("PROBLEMA 1");
        Console.WriteLine(etiqueta);


        // PROBLEMA 2
        Problema2 problema2 = new Problema2();

        string resumenVenta = problema2.CrearResumenVenta(
            1001,
            "Teclado mecánico",
            2,
            25000m);

        Console.WriteLine("\nPROBLEMA 2");
        Console.WriteLine(resumenVenta);


        // PROBLEMA 3
        Product product = new Product("Producto original");

        Problema3 problema3 = new Problema3();

        string comparacion = problema3.CompararCopias(
            10,
            product);

        Console.WriteLine("\nPROBLEMA 3");
        Console.WriteLine(comparacion);


        // PROBLEMA 4
        Problema4 problema4 = new Problema4();

        double promedio = problema4.CalcularPromedio(
            8,
            null,
            10);

        Console.WriteLine("\nPROBLEMA 4");
        Console.WriteLine(promedio);


        // PROBLEMA 5
        Problema5 problema5 = new Problema5();

        Sale ventaMinorista = new RetailSale(10000m);
        Sale ventaMayorista = new WholesaleSale(10000m);

        Console.WriteLine("\nPROBLEMA 5");
        Console.WriteLine(
            problema5.ObtenerImporteFinal(ventaMinorista));

        Console.WriteLine(
            problema5.ObtenerImporteFinal(ventaMayorista));


        // PROBLEMA 6
        Problema6 problema6 = new Problema6();

        string codigo = problema6.NormalizarCodigoProducto(
            " ab 123 x ");

        Console.WriteLine("\nPROBLEMA 6");
        Console.WriteLine(codigo);


        Console.WriteLine("\nPresione Enter para finalizar.");
        Console.ReadLine();
    }
}