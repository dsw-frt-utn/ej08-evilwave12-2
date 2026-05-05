using Dsw2026Ej8.Ejercicio1;
using Dsw2026Ej8.Ejercicio2;
using Dsw2026Ej8.Ejercicio3;
using Dsw2026Ej8.Ejercicio4;
using Dsw2026Ej8.Ejercicio5;
using Dsw2026Ej8.Ejercicio6;

namespace Dsw2026Ej8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("----PROBLEMA 1----\n");
            Console.WriteLine(ProductHelper.ObtenerEtiquetaProducto(123,"Picadillo",9.99m));
            
            Console.WriteLine("\n----PROBLEMA 2----\n");
            Console.WriteLine(Problema2.CrearResumenVenta(321, "Palta", 3, 3000));

            Console.WriteLine("\n----PROBLEMA 3----\n");
            var prod1 = new Product(123, "Picadillo", 9.99m);
            string resultado = Problema3.CompararCopias(3, prod1);
            Console.WriteLine(resultado);

            Console.WriteLine("\n----PROBLEMA 4----\n");
            Console.WriteLine(Problema4.CalcularPromedio(null,-1,10));
            Console.WriteLine(Problema4.CalcularPromedio(2, null, 3));
            Console.WriteLine(Problema4.CalcularPromedio(4, 6, -12));

            Console.WriteLine("\n----PROBLEMA 5----\n");
            Sale s1 = new RetailSale(1000);
            Sale s2 = new WholesaleSale(1000);

            Console.WriteLine(Problema5.ObtenerImporteFinal(s1)); // 1000
            Console.WriteLine(Problema5.ObtenerImporteFinal(s2)); // 900

            Console.WriteLine("\n----PROBLEMA 6----");
            Console.WriteLine(Problema6.NormalizarCodigoProducto("ab 123 x"));
        }
    }
}
