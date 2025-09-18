using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gestor_de_Asistentes
{
    internal class Program
    {
        static void Main(string[] args)
        { 
            ListaCircular asistentes= new ListaCircular();
            string opcion;

            do
            {
                Console.Clear();
                Console.WriteLine("---- ASISTENTES AL CONCIERTO ---");
                Console.WriteLine("1. Agregar asistente");
                Console.WriteLine("2. Mostrar lista de asistentes");
                Console.WriteLine("3. Salir");
                Console.WriteLine("Seleccione una opción:");
                opcion=Console.ReadLine();

                switch(opcion)
                {
                    case "1":
                        Console.WriteLine("Ingrese Nombre del asistente:");
                        string nombre=Console.ReadLine();
                        string categoria = asistentes.Zona();
                        asistentes.Agregar(nombre,categoria);
                        Console.WriteLine("Asitente agregado. Presione una tecla para continuar...");
                        Console.ReadKey();
                        break;

                        case "2":
                        Console.WriteLine("Lista de asistentes:");
                        asistentes.Mostrar();
                        Console.WriteLine("Presione una tecla para continuar...");
                        Console.ReadKey();
                        break;

                        case "3":
                        Console.WriteLine("Registro Finalizado");
                        break;

                    default:
                        Console.WriteLine("Opción no válida. Presione una tecla para intentar de nuevo...");
                        Console.ReadKey();
                        break;
                }
 
            }while(opcion!="3");
        }
    }
}
