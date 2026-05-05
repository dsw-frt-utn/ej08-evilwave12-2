using System;
using System.Collections.Generic;
using System.Text;

namespace Dsw2026Ej8.Ejercicio5
{
    internal class RetailSale : Sale
    {
        public RetailSale(decimal valorVenta) : base(valorVenta) {}
        public override decimal CalculateTotal()
        {
            return _valorVenta;
        }
    }
}
