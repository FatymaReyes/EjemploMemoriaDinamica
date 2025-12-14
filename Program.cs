using System;

namespace EjemploMemoriaDinamica
{
    public class Nodo
    {
        public string Dato;      
        public Nodo Siguiente;   

   
        public Nodo(string valor)
        {
            Dato = valor;
            Siguiente = null;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Demostración de Memoria Dinámica (Lista Enlazada) ===");

            Nodo cabeza = null;
            Nodo actual = null;

            while (true)
            {
                Console.Write("\nEscribe una palabra para guardar en memoria (o 'fin' para salir): ");
                string entrada = Console.ReadLine();

                if (entrada.ToLower() == "fin") break;

                // AQUÍ OCURRE LA MAGIA DE LA MEMORIA DINÁMICA
                // La palabra clave 'new' solicita al Sistema Operativo un nuevo espacio
                // en el Montículo (Heap) en tiempo de ejecución.
                Nodo nuevoNodo = new Nodo(entrada);

                if (cabeza == null)
                {
                    cabeza = nuevoNodo;
                    actual = nuevoNodo;
                }
                else
                {
                    actual.Siguiente = nuevoNodo;
                    actual = nuevoNodo;
                }

                Console.WriteLine($" -> Se ha asignado memoria dinámica para: '{entrada}'");
            }

            Console.WriteLine("\n--- Recuperando datos del Heap ---");
            Nodo temp = cabeza;
            int contador = 1;

            while (temp != null)
            {
                Console.WriteLine($"Posición {contador}: {temp.Dato}");
                temp = temp.Siguiente;
                contador++;
            }

            Console.WriteLine("\nPresiona cualquier tecla para finalizar...");
            Console.ReadKey();
        }
    }
}