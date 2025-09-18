using System;

class Nodo
{
    public int Valor;
    public Nodo Siguiente;

    public Nodo(int valor)
    {
        Valor = valor;
        Siguiente = null;
    }
}

class Pila
{
    private Nodo cima;
    private int contador = 0;

    public void Push(int valor)
    {
        Nodo nuevo = new Nodo(valor);
        nuevo.Siguiente = cima;
        cima = nuevo;
        contador++;
    }

    public int Pop()
    {
        if (EstaVacia())
            throw new InvalidOperationException("La pila está vacía.");

        int valor = cima.Valor;
        cima = cima.Siguiente;
        contador--;
        return valor;
    }

    public int Peek()
    {
        if (EstaVacia())
            throw new InvalidOperationException("La pila está vacía.");

        return cima.Valor;
    }

    public bool EstaVacia()
    {
        return cima == null;
    }

    public void Mostrar()
    {
        if (EstaVacia())
        {
            Console.WriteLine("La pila está vacía.");
            return;
        }

        Console.WriteLine("Elementos en la pila:");
        Nodo actual = cima;
        while (actual != null)
        {
            Console.WriteLine(actual.Valor);
            actual = actual.Siguiente;
        }
    }

    public int Contar()
    {
        return contador;
    }

    public void Limpiar()
    {
        cima = null;
        contador = 0;
    }
}
class Program
{
    static void Main()
    {
        Pila pila = new Pila();
        int opcion;

        do
        {
            Console.WriteLine("\n----- MENÚ PILA -----");
            Console.WriteLine("1. Insertar (Push)");
            Console.WriteLine("2. Eliminar (Pop)");
            Console.WriteLine("3. Ver cima (Peek)");
            Console.WriteLine("4. Mostrar pila");
            Console.WriteLine("5. Contar elementos");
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
                        Console.Write("Ingresa un valor entero: ");
                        int valor = int.Parse(Console.ReadLine());
                        pila.Push(valor);
                        Console.WriteLine("Elemento insertado.");
                        break;

                    case 2:
                        int eliminado = pila.Pop();
                        Console.WriteLine("Elemento eliminado: " + eliminado);
                        break;

                    case 3:
                        Console.WriteLine("Elemento en la cima: " + pila.Peek());
                        break;

                    case 4:
                        pila.Mostrar();
                        break;

                    case 5:
                        Console.WriteLine("Cantidad de elementos: " + pila.Contar());
                        break;

                    case 6:
                        pila.Limpiar();
                        Console.WriteLine("La pila ha sido limpiada.");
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

