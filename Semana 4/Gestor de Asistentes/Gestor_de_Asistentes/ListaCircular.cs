using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gestor_de_Asistentes
{
    internal class ListaCircular
    {
        private Nodo ultimo;

        //AregarAsistente
        public void Agregar(string nombre, string zona)
        {
            Nodo nuevo = new Nodo(nombre, zona);
            if (ultimo == null)
            {
                ultimo = nuevo;
                ultimo.Siguiente = ultimo;
            }
            else
            {
                nuevo.Siguiente = ultimo.Siguiente;
                ultimo.Siguiente = nuevo;
                ultimo = nuevo;
            }
        }

        //Mostrar Asistente
        public void Mostrar()
        {
            if (ultimo == null)
            {
                Console.WriteLine("No hay asistentes registrados");
                return;
            }
            Nodo actual = ultimo.Siguiente;
            Console.WriteLine("\nAsitentes Registrados:");
            do
            {
                Console.WriteLine($" - {actual.Nombre} | Zona:{actual.Zona}");
                actual = actual.Siguiente;
            } while (actual != ultimo.Siguiente);
        }

        //Metodo para agregar Zona
        public string Zona()
        {
            string opcion;
            do
            {
                Console.WriteLine("Seleccione Zona:");
                Console.WriteLine("1. La Playa");
                Console.WriteLine("2. Platinium");
                Console.WriteLine("3. Vip");
                Console.WriteLine("4. Occidente");
                Console.WriteLine("5. Oriente");
                Console.WriteLine("6. Tribuna Norte");
                Console.Write("Opción: ");
                opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        return "La Playa";
                    case "2":
                        return "Platinium";
                    case "3":
                        return "Vip";
                    case "4":
                        return "Occidente";
                    case "5":
                        return "Oriente";
                    case "6":
                        return "Tribuna Norte";
                    default:
                        Console.WriteLine("Opción inválida, seleccione una opción válida.");
                        break;
                }
            } while (true);
        }
    }
}
