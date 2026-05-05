using System;
using System.Collections.Generic;
using System.Text;

namespace Dsw2026Ej8.Ejercicio5
{
    internal class Sale
    {
        protected decimal _valorVenta;
        protected DateTime _fecha;

        public Sale(decimal valorVenta)
        {
            this._valorVenta = valorVenta;
            this._fecha = DateTime.Now;
        }
        public virtual decimal CalculateTotal()
        {
            return _valorVenta;
        }
    }
}
