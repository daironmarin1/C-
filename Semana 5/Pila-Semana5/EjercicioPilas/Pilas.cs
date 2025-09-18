using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EjercicioPilas
{
    internal class Pilas
    {

        private Nodo cima;
        private int contador = 0;

        public void Push (string ingrediente)
        {
            Nodo nuevo = new Nodo(ingrediente);
            nuevo.Siguiente = cima;
            cima = nuevo;
            contador++;
        }

        public string Pop()
        {
            if (EstaVacia())
                throw new InvalidOperationException("La pila está vacía.");

            string ingredientes = cima.Ingredientes;
            cima = cima.Siguiente;
            contador--;
            return ingredientes;
        }


        public string Peek()
        {
            if (EstaVacia())
                throw new InvalidOperationException("La pila está vacía.");

            return cima.Ingredientes;
        }

        public bool EstaVacia()
        {
            return cima == null;
        }

        public void Mostrar()
        {
            if (EstaVacia())
            {
                Console.WriteLine("La pila está vacía.");
                return;
            }

            Console.WriteLine("Elementos en la pila:");
            Nodo actual = cima;
            while (actual != null)
            {
                Console.WriteLine(actual.Ingredientes);
                actual = actual.Siguiente;
            }
        }
        public int Contar()
        {
            return contador;
        }
        public void Limpiar()
        {
            cima = null;
            contador = 0;
        }
    }

}

