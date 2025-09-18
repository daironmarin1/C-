using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Problema_1
{
    internal class Nodo
    {
        public int Dato;
        public Nodo Siguiente;
        public Nodo Anterior;

        public Nodo(int dato)
        {
            Dato=dato;
            Siguiente = null;
            Anterior = null;
            
        }
    }
}
