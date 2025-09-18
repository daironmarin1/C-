using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EjercicioPilas
{
    internal class Nodo
    {
        public string Ingredientes;
        public Nodo Siguiente;

        public Nodo(string ingredientes)
        {
            Ingredientes = ingredientes;
            Siguiente = null;
        }
    }
}
