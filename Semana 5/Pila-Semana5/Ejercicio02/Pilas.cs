using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio02
{
    internal class Pilas
    {
        private Nodo cima;
        private int contador = 0;

        public void Push(string movimiento)
        {
            Nodo nuevo = new Nodo(movimiento);
            nuevo.Siguiente = cima;
            cima = nuevo;
            contador++;
        }

        public string Pop()
        {
            if (EstaVacia())
                throw new InvalidOperationException("La pila está vacía.");

            string movimiento = cima.Movimiento;
            cima = cima.Siguiente;
            contador--;
            return movimiento;
        }

        public string Peek()
        {
            if (EstaVacia())
                throw new InvalidOperationException("La pila está vacía.");

            return cima.Movimiento;
        }

        public bool EstaVacia()
        {
            return cima == null;
        }

        public void Mostrar()
        {
            if (EstaVacia())
            {
                Console.WriteLine("No hay movimientos registrado.");
                return;
            }

            Console.WriteLine("Movimientos realizados:");
            Nodo actual = cima;
            while (actual != null)
            {
                Console.WriteLine(actual.Movimiento);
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
}

