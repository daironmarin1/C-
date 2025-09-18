using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Pilas pila = new Pilas();
            int opcion;

            do
            {
                Console.WriteLine("\n----- AVENTURERO Y SUS PASOS -----");
                Console.WriteLine("1. Moverse ");
                Console.WriteLine("2. Posición actual:");
                Console.WriteLine("3. Retroceder:");
                Console.WriteLine("4. Historial de movimientos");
                Console.WriteLine("5. Contar Movimientos");
                Console.WriteLine("6. Limpiar Movimientos");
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
                            Console.Write("Dirrección (N,S,E,O): ");
                            string movimiento = Console.ReadLine();
                            if (movimiento == "N" || movimiento == "S" ||
                                movimiento == "E" || movimiento == "O")
                            {
                                pila.Push(movimiento);
                                Console.WriteLine("Movimiento realizado.");
                            }
                            else
                            {
                                Console.WriteLine("Dirección inválida. Usa solo N, S, E u O.");
                            }
                            break;

                        case 2:
                            Console.WriteLine("Posición actual: " + pila.Peek());
                            break;

                        case 3:
                            string eliminado = pila.Pop();
                            Console.WriteLine("Movimiento eliminado: " + eliminado);
                            break;

                        case 4:
                            pila.Mostrar();
                            break;

                        case 5:
                            Console.WriteLine("Cantidad de movimientos: " + pila.Contar());
                            break;

                        case 6:
                            pila.Limpiar();
                            Console.WriteLine("Los movimientos han sido eliminados.");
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
