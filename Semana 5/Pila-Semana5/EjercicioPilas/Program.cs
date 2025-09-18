using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EjercicioPilas
{
    internal class Program
    {
        static void Main(string[] args)
        {
                Pilas pila = new Pilas();
                int opcion;

                do
                {
                    Console.WriteLine("\n----- HAMBURGUESAS -----");
                    Console.WriteLine("1. Agregar ingredientes");
                    Console.WriteLine("2. Quitar el ultimo ingrediente");
                    Console.WriteLine("3. Ver cima (Peek)");
                    Console.WriteLine("4. Mostrar Ingredientes");
                    Console.WriteLine("5. Contar Ingredientes");
                    Console.WriteLine("6. Limpiar pila");
                    Console.WriteLine("7. Salir");
                    Console.Write("Selecciona una opción: ");

                    if (!int.TryParse(Console.ReadLine(), out opcion))
                    {
                        Console.WriteLine("Por favor, ingresa un número válido.");
                        continue;
                    }

                    try
                    {
                        switch (opcion)
                        {
                            case 1:
                                Console.Write("Ingresa Ingredientes: ");
                                string ingrediente=Console.ReadLine();
                                pila.Push(ingrediente);
                                Console.WriteLine("Elemento insertado.");
                                break;

                            case 2:
                                string eliminado = pila.Pop();
                                Console.WriteLine("Elemento eliminado: " + eliminado);
                                break;

                            case 3:
                                Console.WriteLine("Elemento en la cima: " + pila.Peek());
                                break;

                            case 4:
                                pila.Mostrar();
                                break;

                            case 5:
                                Console.WriteLine("Cantidad de ingredientes: " + pila.Contar());
                                break;

                            case 6:
                                pila.Limpiar();
                                Console.WriteLine("La hambuguesa ha sido limpiada.");
                                break;

                            case 7:
                                Console.WriteLine("Saliendo del programa...");
                                break;

                            default:
                                Console.WriteLine("Opción no válida.");
                                break;
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Error: " + ex.Message);
                    }

                } while (opcion != 7);
        }
    }
 }

