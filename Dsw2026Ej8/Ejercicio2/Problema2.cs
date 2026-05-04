using System;
using System.Collections.Generic;
using System.Text;

namespace Dsw2026Ej8.Ejercicio2
{
    internal static class Problema2
    {
        public static string CrearResumenVenta(long productCode, string productDescription, int quantity, decimal unitPrice)
        {
            var anonima = new {
                Code = productCode,
                Description = productDescription,
                Quantity = quantity,
                Total = unitPrice * quantity
            };

            return $"{anonima.Code}-{anonima.Description}-{anonima.Total}";
        }
    }
}
