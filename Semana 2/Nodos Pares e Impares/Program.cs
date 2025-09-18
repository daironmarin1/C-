using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nodos_Pares_e_Impares
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ListaEnlazada lista = new ListaEnlazada();
            int opcion, valor;
            do
            {
                Console.WriteLine("\n--- Menú de Lista Enlazada ---");
                Console.WriteLine("1. Insertar al inicio");
                Console.WriteLine("2. Insertar al final");
                Console.WriteLine("3. Eliminar un valor");
                Console.WriteLine("4. Mostrar lista");
                Console.WriteLine("5. Nodos Pares");
                Console.WriteLine("6. Nodos Impares");
                Console.WriteLine("7. Salir");
                Console.Write("Elige una opción: ");
                opcion = int.Parse(Console.ReadLine());
                switch (opcion)
                {
                    case 1:
                        Console.Write("Ingresa el valor a insertar al inicio: ");
                        valor = int.Parse(Console.ReadLine());
                        lista.InsertarInicio(valor);
                        break;
                    case 2:
                        Console.Write("Ingresa el valor a insertar al final: ");
                        valor = int.Parse(Console.ReadLine());
                        lista.InsertarFinal(valor);
                        break;
                    case 3:
                        Console.Write("Ingresa el valor a eliminar: ");
                        valor = int.Parse(Console.ReadLine());
                        lista.Eliminar(valor);
                        break;
                    case 4:
                        lista.MostrarLista();
                        break;
                    case 5:
                        lista.NodosPares();
                        break;
                    case 6:
                        lista.NodosImpares();
                        break;
                    case 7:
                        Console.WriteLine("Saliendo del programa...");
                        break;
                    default:
                        Console.WriteLine("Opción no válida.");
                        break;
                }
            } while (opcion != 7);







        }
    }
}
