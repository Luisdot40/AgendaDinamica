using System;
using System.Text;

namespace AgendaContactosListaEnlazada
{
    /// Clase que representa un contacto de la agenda.
    /// Contiene nombre, teléfono y correo electrónico.
    public class Contacto
    {
        public string Nombre { get; set; }
        public string Telefono { get; set; }
        public string Correo { get; set; }

        public Contacto(string nombre, string telefono, string correo)
        {
            Nombre = nombre;
            Telefono = telefono;
            Correo = correo;
        }

        // Para mostrar el contacto de forma legible en consola.
        public override string ToString()
        {
            return $"Nombre: {Nombre}, Teléfono: {Telefono}, Correo: {Correo}";
        }
    }

    /// Nodo de una lista simplemente enlazada.
    /// Cada nodo guarda un objeto Contacto y una referencia al siguiente nodo.

    public class Nodo
    {
        public Contacto Dato { get; set; }
        public Nodo Siguiente { get; set; }

        public Nodo(Contacto dato)
        {
            Dato = dato;
            Siguiente = null;
        }
    }

    /// Lista simplemente enlazada para gestionar la agenda de contactos.
    /// Nos permite agregar al final, eliminar por nombre y mostrar contactos.

    public class ListaEnlazadaAgenda
    {
        // Referencia al primer nodo de la lista.
        private Nodo cabeza;

        public ListaEnlazadaAgenda()
        {
            cabeza = null;
        }

        /// Agrega un nuevo contacto al final de la lista.
        public void AgregarAlFinal(Contacto nuevo)
        {
            Nodo nuevoNodo = new Nodo(nuevo);

            // Si la lista esta vacia, el nuevo nodo pasa a ser la cabeza.
            if (cabeza == null)
            {
                cabeza = nuevoNodo;
            }
            else
            {
                // Recorremos la lista hasta el ultimo nodo.
                Nodo actual = cabeza;
                while (actual.Siguiente != null)
                {
                    actual = actual.Siguiente;
                }

                // Enlazamos el nuevo nodo al final.
                actual.Siguiente = nuevoNodo;
            }
        }

        /// Elimina el primer contacto cuyo nombre coincida.
        /// Devuelve true si lo encontro y elimino, false si no.
        public bool EliminarPorNombre(string nombreBuscado)
        {
            if (cabeza == null)
            {
                // Lista vacia.
                return false;
            }

            if (cabeza.Dato.Nombre.Equals(nombreBuscado, StringComparison.OrdinalIgnoreCase))
            {
                cabeza = cabeza.Siguiente; // Movemos la cabeza al siguiente nodo.
                return true;
            }

            // Recorremos con dos punteros: anterior y actual.
            Nodo anterior = cabeza;
            Nodo actual = cabeza.Siguiente;

            while (actual != null)
            {
                if (actual.Dato.Nombre.Equals(nombreBuscado, StringComparison.OrdinalIgnoreCase))
                {
                    // Saltamos el nodo actual, es decir, enlazamos anterior con el siguiente de actual.
                    anterior.Siguiente = actual.Siguiente;
                    return true;
                }

                anterior = actual;
                actual = actual.Siguiente;
            }

            // Si llegamos aqui eso significa que no se encontro el nombre.
            return false;
        }

        /// Muestra todos los contactos de la lista.

        public void MostrarContactos()
        {
            if (cabeza == null)
            {
                Console.WriteLine("La agenda está vacía.");
                return;
            }

            Nodo actual = cabeza;
            int index = 1;

            while (actual != null)
            {
                Console.WriteLine($"{index}. {actual.Dato}");
                actual = actual.Siguiente;
                index++;
            }
        }
    }

    /// Programa principal con menú para probar la agenda.

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            ListaEnlazadaAgenda agenda = new ListaEnlazadaAgenda();
            int opcion;

            do
            {
                Console.Clear();
                Console.WriteLine("     AGENDA DE CONTACTOS     ");
                Console.WriteLine("======================================");
                Console.WriteLine("1. Agregar contacto");
                Console.WriteLine("2. Eliminar contacto por nombre");
                Console.WriteLine("3. Mostrar todos los contactos");
                Console.WriteLine("0. Salir");
                Console.WriteLine("======================================");
                Console.Write("Elige una opcion: ");

                if (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    opcion = -1;
                }

                Console.WriteLine();

                switch (opcion)
                {
                    case 1:
                        AgregarContactoMenu(agenda);
                        break;
                    case 2:
                        EliminarContactoMenu(agenda);
                        break;
                    case 3:
                        MostrarContactosMenu(agenda);
                        break;
                    case 0:
                        Console.WriteLine("Saliendo de la agenda...");
                        Pausa();
                        break;
                    default:
                        Console.WriteLine("Opción no valida.");
                        Pausa();
                        break;
                }

            } while (opcion != 0);
        }

        /// Maneja la opción de agregar contacto desde el menu.

        static void AgregarContactoMenu(ListaEnlazadaAgenda agenda)
        {
            Console.WriteLine("=== Agregar nuevo contacto ===\n");
            Console.Write("Nombre: ");
            string nombre = Console.ReadLine() ?? string.Empty;

            Console.Write("Telefono: ");
            string telefono = Console.ReadLine() ?? string.Empty;

            Console.Write("Correo electronico: ");
            string correo = Console.ReadLine() ?? string.Empty;

            Contacto nuevo = new Contacto(nombre, telefono, correo);
            agenda.AgregarAlFinal(nuevo);

            Console.WriteLine("\nContacto agregado al final de la lista.");
            Pausa();
        }

        /// Maneja la opción de eliminar contacto desde el menú.

        static void EliminarContactoMenu(ListaEnlazadaAgenda agenda)
        {
            Console.WriteLine("=== Eliminar contacto por nombre ===\n");
            Console.Write("Introduce el nombre del contacto a eliminar: ");
            string nombre = Console.ReadLine() ?? string.Empty;

            bool eliminado = agenda.EliminarPorNombre(nombre);

            if (eliminado)
            {
                Console.WriteLine($"\nEl contacto \"{nombre}\" fue eliminado correctamente.");
            }
            else
            {
                Console.WriteLine($"\nNo se encontro un contacto con el nombre \"{nombre}\".");
            }
            Pausa();
        }

        /// Maneja la opción de mostrar contactos desde el menú.

        static void MostrarContactosMenu(ListaEnlazadaAgenda agenda)
        {
            Console.WriteLine("=== Lista de contactos ===\n");
            agenda.MostrarContactos();
            Pausa();
        }
  
        /// Pausa para que el usuario pueda leer.
        static void Pausa()
        {
            Console.WriteLine("\nPresiona cualquier tecla para continuar...");
            Console.ReadKey();
        }
    }
}
