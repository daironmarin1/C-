using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gestor_de_Asistentes
{
    internal class Nodo
    {
        public string Nombre;
        public string Zona;
        public Nodo Siguiente;

        public Nodo(string nombre, string zona)
        {
            Nombre = nombre;
            Zona = zona;
            Siguiente = null;
        }

       
    }
}
