using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Problema_1
{
    internal class Program
    {
        static void Main(string[] args)
        { 
            ListaCircularDobleEnlazada lista = new ListaCircularDobleEnlazada();
            int opcion, id;
            do
            {
                Console.WriteLine("\n---Menú de Lista Enlazada---");
                Console.WriteLine("1. Insertar canción");
                Console.WriteLine("2. Buscar canción");
                Console.WriteLine("3. Eliminar canción");
                Console.WriteLine("4. Mostrar playlist");
                Console.WriteLine("5. Siguiente canción");
                Console.WriteLine("6. Anterior canción");
                Console.WriteLine("7. Salir de la Playlist");
                Console.Write("Elige una opción: ");
                opcion = int.Parse(Console.ReadLine());

                switch (opcion)
                {
                    case 1:
                        Console.Write("Ingrese ID de la canción: ");
                        id = int.Parse(Console.ReadLine());
                        Console.WriteLine($"Canción {id} añadida a la PlayList.");
                        lista.Añadir(id);
                        break;
                    case 2:
                        Console.Write("Ingrese ID a buscar: ");
                        id = int.Parse(Console.ReadLine());
                        if (lista.Buscar(id))
                            Console.WriteLine($"Canción {id} encontrada.");
                        else
                            Console.WriteLine("Canción no encontrada.");
                        break;
                    case 3:
                        Console.Write("Ingrese ID a Eliminar: ");
                        id = int.Parse(Console.ReadLine());
                        lista.Eliminar(id);
                        break;
                    case 4:
                        lista.MostrarPlayList();
                        break;
                    case 5:
                        lista.SiguienteCancion();
                        break;
                        case 6:
                        lista.AnteriorCancion();
                        break;
                    case 7:
                        Console.WriteLine("Saliendo de la PlayList...");
                        break;
                    default:
                        Console.WriteLine("Opción no válida.");
                        break;
                }
                if (lista.CancionActual() != -1)
                    Console.WriteLine($"Canción actual: {lista.CancionActual()}");
                else
                    Console.WriteLine("No hay canción en reproducción.");
            } while (opcion != 7);
        }
    }
}

