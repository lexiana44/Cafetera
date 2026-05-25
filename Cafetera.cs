using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio9Cafetera
{
    public class Cafetera
    {
        private int _capacidadMaxima;
        private int _cantidadActual;

        public Cafetera(int capacidadMaxima, int cantidadActual)
        {
            CapacidadMaxima = capacidadMaxima;
            CantidadActual = cantidadActual;
        }

        public int CapacidadMaxima
        {
            get { return _capacidadMaxima; }
            set { _capacidadMaxima = value; }
        }

        public int CantidadActual
        {
            get { return _cantidadActual; }
            set
            {
                if (value <= _capacidadMaxima)
                    _cantidadActual = value;
            }
        }

        public void llenarCafetera()
        {
            CantidadActual = CapacidadMaxima;
        }

        public void servirTaza(int cantidad)
        {
            CantidadActual = CantidadActual - cantidad;
        }

        public void vaciarCafetera()
        {
            CantidadActual = 0;
        }
    }
}