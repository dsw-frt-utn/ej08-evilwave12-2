using System;
using System.Collections.Generic;
using System.Text;

namespace Dsw2026Ej8.Problema1
{
    internal static partial class ProductHelper
    {
        public static string formatearPrecio(decimal price)
        {
            return price.ToString("C");
        }
    }
}
