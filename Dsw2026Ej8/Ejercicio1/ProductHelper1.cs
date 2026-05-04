using System;
using System.Collections.Generic;
using System.Text;

namespace Dsw2026Ej8.Ejercicio1
{
    internal static partial class ProductHelper
    {
        public static string ObtenerEtiquetaProducto(long code, string description, decimal price)
        {
            string precioFormateado = formatearPrecio(price);
            return $"[{code}] {description} - {precioFormateado}";
        }
    }
}
