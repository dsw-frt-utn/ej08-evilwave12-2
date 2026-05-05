using System;
using System.Collections.Generic;
using System.Text;

namespace Dsw2026Ej8.Ejercicio4
{
    internal class Problema4
    {
        public static double CalcularPromedio(int? nota1, int? nota2, int? nota3)
        {
            double promedio;
            double cantidadNotas = 0;
            double? b1 = null,b2 = null, b3 = null;

            if (nota1.HasValue && nota1 >= 0 && nota1 <= 10) { cantidadNotas++; b1 = nota1; }
            if (nota2.HasValue && nota2 >= 0 && nota2 <= 10) { cantidadNotas++; b2 = nota2; }
            if (nota3.HasValue && nota3 >= 0 && nota3 <= 10) { cantidadNotas++; b3 = nota3; }

            if (cantidadNotas == 0) { return 0; }

            return promedio = ((b1 ?? 0) + (b2 ?? 0) + (b3 ?? 0)) / cantidadNotas;
        }
    }
}
