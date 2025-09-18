using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Semana02_Actividad
{
    class ListaEnlazada
    {
        public Nodo cabeza;

        public ListaEnlazada()
        {
            cabeza = null;
        }

        //Insertar en lista
        public void Insertar(int dato)
        {
            Nodo nuevo = new Nodo(dato);
            if (cabeza == null)
            {
                cabeza = nuevo;
            }
            else
            {
                Nodo temp = cabeza;
                while (temp.Siguiente != null)
                { 
                temp = temp.Siguiente;
            }
                temp.Siguiente = nuevo;
            }
        }

        //Mostrar números ingresados
        public void Mostrar()
        {
            Nodo temp = cabeza;
            Console.Write("Contenido de la lista: ");
            while (temp != null)
            {
                Console.Write(temp.Dato + " -> ");
                temp = temp.Siguiente;
            }
            Console.WriteLine("null");
        }

        // Método para obtener la cantidad de elementos en la lista.
        public int ObtenerCantidad()
        {
            int cantidad = 0;
            Nodo temp = cabeza;
            while (temp != null)
            {
                cantidad++;
                temp = temp.Siguiente;
            }
            return cantidad;
        }

       //Método para obtener sumatoria
        public int ObtenerSumatoria()
        {
            int sumatoria = 0;
            Nodo temp = cabeza;
            while (temp != null)
            {
                sumatoria += temp.Dato;
                temp = temp.Siguiente;
            }
            return sumatoria;
        }

       //Metodo para mostrar estadisticas
        public static void MostrarEstadisticas(string nombreLista, ListaEnlazada lista)
        {
            Console.WriteLine($"\n--- Lista: {nombreLista} ---");
            lista.Mostrar();
            int cantidad = lista.ObtenerCantidad();
            int sumatoria = lista.ObtenerSumatoria();
            double promedio = (cantidad > 0) ? (double)sumatoria / cantidad : 0;
            Console.WriteLine($"Cantidad: {cantidad}");
            Console.WriteLine($"Sumatoria: {sumatoria}");
            Console.WriteLine($"Promedio: {promedio:F2}"); // Formato a 2 decimales
        }

        //Metodo para mostrar estatisticas de las sublistas
        public static void MostrarEstadisticasSublistas(ListaEnlazada lUnidades, ListaEnlazada lDecenas, ListaEnlazada lCentenas, ListaEnlazada lMillares)
        {
            Console.WriteLine("\n--- ESTADÍSTICAS DE SUBLISTAS ---");
            MostrarEstadisticas("Unidades (1 cifra)", lUnidades);
            MostrarEstadisticas("Decenas (2 cifras)", lDecenas);
            MostrarEstadisticas("Centenas (3 cifras)", lCentenas);
            MostrarEstadisticas("Millares (4 cifras)", lMillares);
        }

        //Metodo para clasificar y Mostrar
        public static void ClasificarYMostrar(ListaEnlazada original, ListaEnlazada lUnidades, ListaEnlazada lDecenas, ListaEnlazada lCentenas, ListaEnlazada lMillares)
        {
            if (original.cabeza == null)
            {
                Console.WriteLine("La lista original está vacía. No hay nada que clasificar.");
                return;
            }

            // Reiniciar las sublistas antes de cada clasificación para evitar duplicados.
            lUnidades.cabeza = null;
            lDecenas.cabeza = null;
            lCentenas.cabeza = null;
            lMillares.cabeza = null;

            Nodo temp = original.cabeza;
            while (temp != null)
            {
                int numero = temp.Dato;
                if (numero >= 1 && numero <= 9)
                {
                    lUnidades.Insertar(numero);
                }
                else if (numero >= 10 && numero <= 99)
                {
                    lDecenas.Insertar(numero);
                }
                else if (numero >= 100 && numero <= 999)
                {
                    lCentenas.Insertar(numero);
                }
                else if (numero >= 1000 && numero <= 9999)
                {
                    lMillares.Insertar(numero);
                }
                temp = temp.Siguiente;
            }

            MostrarEstadisticasSublistas(lUnidades, lDecenas, lCentenas, lMillares);
        }

        //Metodo para mostrar la lista global
        public static void MostrarTotalesGlobales(ListaEnlazada lista)
        {
            if (lista.cabeza == null)
            {
                Console.WriteLine("La lista original está vacía. No hay totales globales.");
                return;
            }

            Console.WriteLine("\n--- TOTALES GLOBALES ---");
            Console.WriteLine($"Cantidad total de elementos: {lista.ObtenerCantidad()}");
            Console.WriteLine($"Sumatoria total de elementos: {lista.ObtenerSumatoria()}");
        }
    }
}

