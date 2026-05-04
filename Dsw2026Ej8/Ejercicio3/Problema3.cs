using System;
using System.Collections.Generic;
using System.Text;

namespace Dsw2026Ej8.Ejercicio3
{
    internal static class Problema3
    {
        public static string CompararCopias(int originalValue, Product product)
        {
            int copiaValor = originalValue;
            copiaValor++;
            Product copiaProducto = product;
            copiaProducto.setDescription(product.getDescription() + "_");

            return $"{originalValue}-{copiaValor}-{product.getDescription()}";
        }
    }
}
