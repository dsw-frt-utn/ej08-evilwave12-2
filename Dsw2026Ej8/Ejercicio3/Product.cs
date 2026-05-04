using System;
using System.Collections.Generic;
using System.Text;

namespace Dsw2026Ej8.Ejercicio3
{
    internal class Product
    {
        private int id;
        private string description;
        private decimal price;

        public Product(int id, string description, decimal price)
        {
            this.id = id;
            this.description = description;
            this.price = price;
        }

        public string getDescription()
        {
            return description;
        }

        public void setDescription(string description)
        {
            this.description = description;
        }
    }
}
