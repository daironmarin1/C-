using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Nodos_Pares_e_Impares
{
    internal class ListaEnlazada
    {
        private Nodo cabeza;

        public ListaEnlazada()
        {
            cabeza = null;
        }
        // Método para insertar al inicio
        public void InsertarInicio(int valor)
        {
            Nodo nuevoNodo = new Nodo(valor);
            nuevoNodo.Siguiente = cabeza;
            cabeza = nuevoNodo;
            Console.WriteLine($"Insertado {valor} al inicio.");
        }

        // Método para insertar al final
        public void InsertarFinal(int valor)
        {
            Nodo nuevoNodo = new Nodo(valor);
            if (cabeza == null)
            {
                cabeza = nuevoNodo;
            }
            else
            {
                Nodo actual = cabeza;
                while (actual.Siguiente != null)
                {
                    actual = actual.Siguiente;
                }
                actual.Siguiente = nuevoNodo;
            }
            Console.WriteLine($"Insertado {valor} al final.");
        }
        // Método para eliminar un nodo por valor
        public void Eliminar(int valor)
        {
            if (cabeza == null)
            {
                Console.WriteLine("La lista está vacía.");
                return;
            }

            // Si el nodo a eliminar es el primero
            if (cabeza.Valor == valor)
            {
                cabeza = cabeza.Siguiente;
                Console.WriteLine($"Eliminado {valor}.");
                return;
            }

            // Buscar el nodo a eliminar
            Nodo actual = cabeza;
            Nodo anterior = null;

            while (actual != null && actual.Valor != valor)
            {
                anterior = actual;
                actual = actual.Siguiente;
            }

            if (actual == null)
            {
                Console.WriteLine($"No se encontró {valor} en la lista.");
                return;
            }

            anterior.Siguiente = actual.Siguiente;
            Console.WriteLine($"Eliminado {valor}.");
        }

        // Método para mostrar la lista
        public void MostrarLista()
        {
            if (cabeza == null)
            {
                Console.WriteLine("La lista está vacía.");
                return;
            }

            Nodo actual = cabeza;
            Console.Write("Lista enlazada: ");
            while (actual != null)
            {
                Console.Write(actual.Valor + " -> ");
                actual = actual.Siguiente;
            }
            Console.WriteLine("null");
        }

        //Método que devuelva los numeros pares que se encuentran en la lista
        public void NodosPares()
        {
            Nodo actual = cabeza;
            Console.WriteLine("Nodos con valores pares");
            while (actual != null)
            {
                if (actual.Valor % 2 == 0)
                {
                    Console.WriteLine(actual.Valor);
                }
                actual = actual.Siguiente;
            }
            //Método que devuelva los numeros impares que se encuentran en la lista

        }
        public void NodosImpares()
        {
            Console.WriteLine("Nodos con valores impares");
            Nodo actual=cabeza;
            while (actual != null)
            {
                if (actual.Valor % 2 != 0)
                {
                    Console.WriteLine(actual.Valor);
                }
                actual = actual.Siguiente;
            }

        }
    }
}





        
    
