using System;
using System.Collections.Generic;
using System.Text;

namespace Ahorro.Models
{
    internal class AhorrosModel
    {
        public decimal metaAhorro { get; set; }
        public decimal ahorroActual { get; set; }
        public decimal nuevoAporte { get; set; }

        public AhorrosModel(decimal metaAhorro, decimal ahorroActual, decimal nuevoAporte)
        {
            this.metaAhorro = metaAhorro;
            this.ahorroActual = ahorroActual;
            this.nuevoAporte = nuevoAporte;
        }

        public decimal CalcularAhorroAcumulado()
        {
            return ahorroActual + nuevoAporte;
        }

        public decimal CalcularPorcentajeAhorro()
        {
            if (metaAhorro == 0)
            {
                throw new DivideByZeroException("La meta de ahorro no puede ser cero.");
            }
            return (CalcularAhorroAcumulado() / metaAhorro) * 100;
        }
    }
}
