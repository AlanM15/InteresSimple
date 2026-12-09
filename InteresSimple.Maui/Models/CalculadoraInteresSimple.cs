using System;
using System.Collections.Generic;
using System.Text;

namespace InteresSimple.Maui.Models
{
    public static class CalculadoraInteresSimple
    {
        public static decimal CalcularInteresDelPeriodo(decimal montoInicial, decimal tasaInteresPorcentaje, decimal duracionAnios)
        {
            decimal tasaEnFraccion = tasaInteresPorcentaje / 100m;
            return montoInicial * tasaEnFraccion * duracionAnios;
        }
        public static decimal CalcularImporteTotalPagado(decimal montoInicial, decimal tasaInteresPorcentaje, decimal duracionAnios)
        {
            return montoInicial + CalcularInteresDelPeriodo(montoInicial, tasaInteresPorcentaje, duracionAnios);
        }
    }
}
