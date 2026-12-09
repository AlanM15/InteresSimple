using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using InteresSimple.Maui.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace InteresSimple.Maui.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        [ObservableProperty]
        private string _montoInicial = string.Empty;
        [ObservableProperty]
        private string _tasaInteres = string.Empty;

        [ObservableProperty]
        private string _duracionAños = string.Empty;
        [ObservableProperty]
        private string _importeInteres = string.Empty;

        [ObservableProperty]
        private string _importeTotal = string.Empty;
        [RelayCommand]
        public void Calcular()
        {
            if (decimal.TryParse(MontoInicial, out decimal monto)  && decimal.TryParse(TasaInteres, out decimal tasa) && decimal.TryParse(DuracionAños, out decimal duracion))
            {
                decimal interes = CalculadoraInteresSimple.CalcularInteresDelPeriodo(monto, tasa, duracion);
                decimal total = CalculadoraInteresSimple.CalcularImporteTotalPagado(monto, interes);
                ImporteInteres = interes.ToString("C2");
                ImporteTotal = total.ToString("C2");
            }
        }
        [RelayCommand]
        public void Limpiar()
        {
            MontoInicial = string.Empty;
            TasaInteres = string.Empty;
            DuracionAños = string.Empty;
            ImporteInteres = string.Empty;
            ImporteTotal = string.Empty;
        }
    }
}
