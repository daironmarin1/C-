using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio02
{
    internal class Nodo
    {
        public string Movimiento;
        public Nodo Siguiente;

        public Nodo(string movimiento)
        {
            Movimiento = movimiento;
            Siguiente = null;
        }
    }
}
