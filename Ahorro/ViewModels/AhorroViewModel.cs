using System;
using System.Collections.Generic;
using System.Text;
using System.Globalization;
using System.Windows.Input;
using Ahorro.Models;

namespace Ahorro.ViewModels
{
    internal class AhorroViewModel : ViewModelBase
    {   
        private string _metaAhorro = string.Empty;
        private string _ahorroActual = string.Empty;
        private string _nuevoAporte = string.Empty;

        private string _resultado = string.Empty;
        private string _porcentaje = string.Empty;
        private string _mensajeError = string.Empty;

        public AhorroViewModel()
        {
            CalcularCommand = new Command(CalcularAhorro);
        }

        public string MetaAhorro
        {
            get => _metaAhorro;
            set => { if (SetProperty(ref _metaAhorro, value)) LimpiarResultado(); }
        }

        public string AhorroActual
        {
            get => _ahorroActual;
            set => { if (SetProperty(ref _ahorroActual, value)) LimpiarResultado(); }
        }

        public string NuevoAporte
        {
            get => _nuevoAporte;
            set => { if (SetProperty(ref _nuevoAporte, value)) LimpiarResultado()}
        }

        public string Resultado
        {
            get => _resultado;
            set => SetProperty(ref _resultado, value))
            
        }

        public string Porcentaje
        {
            get => _porcentaje;
            private set
            {
                if (SetProperty(ref _porcentaje, value))
                    OnPropertyChange(nameof(TienePorcentaje));
            }
        }

        public string MensajeError
        {
            get => _mensajeError;
            private set
            {
                if (SetProperty(ref _mensajeError, value))
                    OnPropertyChange(nameof(TieneMensajeError));
            }
        }
        public bool TieneResultado => !string.IsNullOrEmpty(Resultado);
        public bool TienePorcentaje => !string.IsNullOrEmpty(Porcentaje);
        public bool TieneMensajeError => !string.IsNullOrEmpty(MensajeError);

        public ICommand CalcularCommand { get; }

        public void CalcularAhorro()
        {
            LimpiarResultado();
            if(!TryLeerAhorro(MetaAhorro, "Meta de Ahorro", out var meta,out var error) ||
               !TryLeerAhorro(AhorroActual, "Ahorro Actual", out var actual,out error) ||
               !TryLeerAhorro(NuevoAporte, "Nuevo Aporte", out var aporte,out error))
            {
                MensajeError = error;
                return;
            }
            var modelo = new AhorrosModel(meta, actual, aporte);
            decimal ahorroAcumulado = modelo.CalcularAhorroAcumulado();
            decimal porcentajeAhorro = modelo.CalcularPorcentajeAhorro();

            Porcentaje = ObtenerPorcentaje(porcentajeAhorro);
            Resultado = $"Ahorro Acumulado: {ahorroAcumulado:C2}";
        }

        private static bool TryLeerAhorro(string input, string nombreCampo, out decimal valor, out string error)
        {
            if (!decimal.TryParse(input, NumberStyles.Number, CultureInfo.InvariantCulture, out valor))
            {
                error = $"El valor ingresado para {nombreCampo} no es válido.";
                return false;
            }
            if (valor < 0)
            {
                error = $"El valor ingresado para {nombreCampo} no puede ser negativo.";
                return false;
            }
            error = null;
            return true;
        }

        private static string ObtenerPorcentaje(decimal porcentaje)
        {
            if(porcentaje < 25)
            {
                return "Inicial";
            }
            if(porcentaje < 50 && porcentaje > 25)
            {
                return "En progreso";
            }
            if (porcentaje < 100 && porcentaje > 50)
            {
                return "Avanzado";
            }
            return "Meta alcanzada";
        }

        private void LimpiarResultado()
        {
            Resultado = string.Empty;
            Porcentaje = string.Empty;
            MensajeError = string.Empty;
        }

    }
}
