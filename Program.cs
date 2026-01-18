
using System;

namespace ListasEnlazadas
{
    class Nodo
    {
        public int Dato;
        public Nodo Siguiente;

        public Nodo(int dato)
        {
            Dato = dato;
            Siguiente = null;
        }
    }

    class ListaEnlazada
    {
        private Nodo cabeza;

        public void InsertarFinal(int dato)
        {
            Nodo nuevo = new Nodo(dato);
            if (cabeza == null)
                cabeza = nuevo;
            else
            {
                Nodo actual = cabeza;
                while (actual.Siguiente != null)
                    actual = actual.Siguiente;
                actual.Siguiente = nuevo;
            }
        }

        public int ContarElementos()
        {
            int contador = 0;
            Nodo actual = cabeza;
            while (actual != null)
            {
                contador++;
                actual = actual.Siguiente;
            }
            return contador;
        }

        public void InvertirLista()
        {
            Nodo anterior = null;
            Nodo actual = cabeza;
            Nodo siguiente;

            while (actual != null)
            {
                siguiente = actual.Siguiente;
                actual.Siguiente = anterior;
                anterior = actual;
                actual = siguiente;
            }
            cabeza = anterior;
        }

        public void Mostrar()
        {
            Nodo actual = cabeza;
            while (actual != null)
            {
                Console.Write(actual.Dato + " -> ");
                actual = actual.Siguiente;
            }
            Console.WriteLine("null");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            ListaEnlazada lista = new ListaEnlazada();

            lista.InsertarFinal(10);
            lista.InsertarFinal(20);
            lista.InsertarFinal(30);
            lista.InsertarFinal(40);

            Console.WriteLine("Lista original:");
            lista.Mostrar();

            Console.WriteLine("Cantidad de elementos: " + lista.ContarElementos());

            lista.InvertirLista();
            Console.WriteLine("Lista invertida:");
            lista.Mostrar();

            Console.ReadKey();
        }
    }
}
