using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Semana02_Actividad
{
    class Program
    {
        static void Main(string[] args)
        {
            ListaEnlazada listaOriginal = new ListaEnlazada();
            ListaEnlazada unidades = new ListaEnlazada();
            ListaEnlazada decenas = new ListaEnlazada();
            ListaEnlazada centenas = new ListaEnlazada();
            ListaEnlazada millares = new ListaEnlazada();
            Console.WriteLine("Ingrese números para la lista (0 para terminar):");

            int opcion;
            do
            {
                Console.WriteLine("\n--- MENU LISTA ENLAZADA SIMPLE ---");
                Console.WriteLine("1. Insertar números:");
                Console.WriteLine("2. Mostrar lista Original:");
                Console.WriteLine("3. Mostrar SubLista con Estadisticas:");
                Console.WriteLine("4. Mostrar Totales Globales:");  
                Console.WriteLine("0. Salir");
                Console.Write("Opcion: ");
                opcion = int.Parse(Console.ReadLine());

                switch (opcion)
                {
                    case 1:
                        Console.WriteLine("Ingrese números (ingrese 0 para terminar):");
                        int num;
                        while (true)
                        {
                            Console.Write("Número: ");
                            if (int.TryParse(Console.ReadLine(), out num))
                            {
                                if (num == 0)
                                {
                                    break;
                                }
                                else if (num >= 1 && num <= 9999)
                                {
                                    listaOriginal.Insertar(num);
                                }
                                else
                                {
                                    Console.WriteLine("Número inválido. Por favor ingrese un número entre 1 y 9999.");
                                }
                            }
                            else
                            {
                                Console.WriteLine("Entrada inválida. Por favor ingrese un número entero.");
                            }
                        }
                        break;
                    case 2:
                        listaOriginal.Mostrar();
                        break;
                    case 3:
                        ListaEnlazada.ClasificarYMostrar(listaOriginal, unidades, decenas, centenas, millares);
                        break;
                    case 4:
                        ListaEnlazada.MostrarTotalesGlobales(listaOriginal);
                        break;
                        case 0:
                        Console.WriteLine("Saliendo del programa...");
                        break;
                        default:
                        Console.WriteLine("Opción no válida. Intente de nuevo.");
                        break;
                }
            } while (opcion != 0);
        }
    }
}

            
    

