using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Problema_1
{
    internal class ListaCircularDobleEnlazada
    {
        private Nodo cabeza;
        private Nodo actual;

        public ListaCircularDobleEnlazada()
        {
            actual = null;
            cabeza = null;
        }
        //Añadir al final
        public void Añadir(int dato)
        {
            Nodo nuevo = new Nodo(dato);

            if (cabeza == null)
            {
                cabeza = nuevo;
                cabeza.Siguiente = cabeza;
                cabeza.Anterior = cabeza;

                actual = cabeza;
            }
            else
            {
                Nodo ultimo = cabeza.Anterior;

                ultimo.Siguiente = nuevo;
                nuevo.Anterior = ultimo;

                nuevo.Siguiente = cabeza;
                cabeza.Anterior = nuevo;
            }
        }

        // Buscar un nodo
        public bool Buscar(int dato)
        {
            if (cabeza == null) return false;

            Nodo actual = cabeza;
            do
            {
                if (actual.Dato == dato)
                    return true;

                actual = actual.Siguiente;
            } while (actual != cabeza);

            return false;
        }

        //Eliminar
        public void Eliminar(int dato)
        {
            if (cabeza == null) return;

            Nodo temp = cabeza;

            do
            {
                if (temp.Dato == dato)
                {
                    if (actual.Siguiente == actual && actual.Anterior == actual) // único nodo
                    {
                        cabeza = null;
                        actual = null;
                    }
                    else
                    {
                        temp.Anterior.Siguiente = temp.Siguiente;
                        temp.Siguiente.Anterior = temp.Anterior;

                        if (temp == cabeza)
                            cabeza = temp.Siguiente;

                        if (temp == actual)
                            actual = temp.Siguiente;
                    }

                    Console.WriteLine($"Canción {dato} eliminada.");
                    return;
                }

                temp = temp.Siguiente;

            } while (temp != cabeza);

            Console.WriteLine("Canción no encontrada.");
        }

        //Mostrar playlist
        public void MostrarPlayList()
        {
            if (cabeza == null)
            {
                Console.WriteLine("PlayList vacía.");
                return;
            }

            Nodo actual = cabeza;
            Console.Write("PlayList: ");
            do
            {
                Console.Write($"{actual.Dato} -> ");
                actual = actual.Siguiente;
            } while (actual != cabeza);
            Console.WriteLine("(inicio)");

        }

        //Funcionalidad "Siguiente canción"
        public void SiguienteCancion()
        {
            if (actual != null)
            {
                actual = actual.Siguiente;
                Console.WriteLine($"Siguiente canción: -> {actual.Dato}");
            }
            else
            {
                Console.WriteLine("La playlist está vacía.");
            }
        }
        public void AnteriorCancion()
        {
            if (actual != null)
            {
                actual = actual.Anterior;
                Console.WriteLine($"Anterior cancion: <- {actual.Dato}");
            }
            else
            {
                Console.WriteLine("La playlist está vacía.");
            }
        }

        public int CancionActual()
        {
            return actual != null ? actual.Dato : -1;
        }
    }
}
