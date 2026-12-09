using System;
using System.Collections.Generic;
using System.Text;

namespace InteresSimple.Maui.Models
{
    public static class CalculadoraInteresSimple
    {
        public static decimal CalcularInteresDelPeriodo(decimal montoInicial, decimal tasaInteresPorcentaje, decimal duracionAños)
        {
            decimal tasaEnFraccion = tasaInteresPorcentaje / 100m;
            return montoInicial * tasaEnFraccion * duracionAños;
        }
        public static decimal CalcularImporteTotalPagado(decimal montoInicial, decimal importeInteres)
        {
            return montoInicial + importeInteres;
        }
    }
}
