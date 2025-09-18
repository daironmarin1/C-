using System;
class Nodo
{
    public int Valor; // Valor del nodo
    public Nodo Siguiente; // Referencia al siguiente nodo
    public Nodo(int valor)
    {
        Valor = valor;
        Siguiente = null;
    }
}
class ListaEnlazada
{
    private Nodo cabeza; // Primer nodo de la lista
    public ListaEnlazada()
    {
        cabeza = null;
    }
    // Método para insertar al inicio
    public void InsertarInicio(int valor)
    {
        Nodo nuevoNodo = new Nodo(valor);
        nuevoNodo.Siguiente = cabeza;
        cabeza = nuevoNodo;
        Console.WriteLine($"Insertado {valor} al inicio.");
    }
    // Método para insertar al final
    public void InsertarFinal(int valor)
    {
        Nodo nuevoNodo = new Nodo(valor);
        if (cabeza == null)
        {
            cabeza = nuevoNodo;
        }
        else
        {
            Nodo actual = cabeza;
            while (actual.Siguiente != null)
            {
                actual = actual.Siguiente;
            }
            actual.Siguiente = nuevoNodo;
        }
        Console.WriteLine($"Insertado {valor} al final.");
    }
    //Metodo que cuente la cantidad de nodos
    //este metodo cuenta cuántos nodos hay en la lista enlazada
    public int ContarNodos()
    {
        //1.inicializa un contador en 0
        int contador = 0;
        //2.empieza desde el nodo "cabeza"p
        Nodo actual = cabeza;
        //3.recorre la lista desde la cabeza hasta que ya no haya más nodos 
        while (actual != null)
        {
            //4.cada dato se suma 1 al contador
            contador++;
            actual = actual.Siguiente;
        }
        {
            //5.Al terminar el recorrido, se devuelve el total de nodos
            return contador;
        }
        }

    //Metodo que muestre los nodos con numeros pares
    //este metodo recorre toda la lista y muestra solamente los valores pares
    public void MostrarNodosPares()
    {
        //1.empieza desde el nodo cabeza
        Nodo actual = cabeza;
        Console.WriteLine("Nodos con valores pares:");  
        //2.recorre la lista con un while hasta que no existan más nodos
        while (actual != null)
        {
            //3.Dentro del bucle, verifica si el valor del nodo es par 
            if (actual.Valor % 2 == 0)
            {
                //4.Si es par, se muestra en pantalla 
                Console.WriteLine(actual.Valor);
            }
            //5.´pse avanza al siguiente nodo con actual 
            actual = actual.Siguiente;
        }
    }


    // Método para eliminar un nodo por valor
    public void Eliminar(int valor)
    {
        if (cabeza == null)
        {
            Console.WriteLine("La lista está vacía.");
            return;
        }
        // Si el nodo a eliminar es el primero
        if (cabeza.Valor == valor)
        {
            cabeza = cabeza.Siguiente;
            Console.WriteLine($"Eliminado {valor}.");
            return;
        }
        // Buscar el nodo a eliminar
        Nodo actual = cabeza;
        Nodo anterior = null;
        while (actual != null && actual.Valor != valor)
        {
            anterior = actual;
            actual = actual.Siguiente;
        }
        if (actual == null)
        {
            Console.WriteLine($"No se encontró {valor} en la lista.");
            return;
        }
        anterior.Siguiente = actual.Siguiente;
        Console.WriteLine($"Eliminado {valor}.");
    }
    // Método para mostrar la lista
    public void MostrarLista()
    {
        if (cabeza == null)
        {
            Console.WriteLine("La lista está vacía.");
            return;
        }
        Nodo actual = cabeza;
        Console.Write("Lista enlazada: ");
        while (actual != null)
        {
            Console.Write(actual.Valor + " -> ");
            actual = actual.Siguiente;
        }
        Console.WriteLine("null");
    }
}
class Program
{
    static void Main()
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
            Console.WriteLine("5. Contar nodos");
            Console.WriteLine("6. Mostrar nodos pares");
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
                    int cantidad = lista.ContarNodos();
                    Console.WriteLine("Cantidad de nodos en la lista: " + cantidad);
                    break;
                    case 6:
                    lista.MostrarNodosPares();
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