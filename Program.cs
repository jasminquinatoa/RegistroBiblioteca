using System;
using System.Collections.Generic;

namespace RegistroBiblioteca
{
    // Defino mi clase Libro para modelar los atributos que necesito registrar
    public class Libro
    {
        public string Isbn { get; set; }
        public string Titulo { get; set; }
        public string Autor { get; set; }
        public string Categoria { get; set; }

        public Libro(string isbn, string titulo, string autor, string categoria)
        {
            Isbn = isbn;
            Titulo = titulo;
            Autor = autor;
            Categoria = categoria;
        }

        public override string ToString()
        {
            return $"ISBN: {Isbn} | Título: {Titulo} | Autor: {Autor} | Categoría: {Categoria}";
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Declaro mi conjunto (HashSet) para controlar la unicidad de los códigos ISBN sin permitir duplicados
            HashSet<string> isbnsUnicos = new HashSet<string>();
            
            // Declaro mi mapa (Dictionary) para asociar el ISBN (clave) con los datos completos del libro (valor)
            Dictionary<string, Libro> catalogoLibros = new Dictionary<string, Libro>();

            int opcion = 0;
            do
            {
                Console.Clear();
                Console.WriteLine("========================================");
                Console.WriteLine("   SISTEMA DE GESTIÓN DE BIBLIOTECA     ");
                Console.WriteLine("========================================");
                Console.WriteLine("1. Registrar nuevo libro");
                Console.WriteLine("2. Buscar libro por código ISBN");
                Console.WriteLine("3. Listar todos los libros registrados");
                Console.WriteLine("4. Salir");
                Console.Write("Seleccione una opción: ");

                if (int.TryParse(Console.ReadLine(), out opcion))
                {
                    switch (opcion)
                    {
                        case 1:
                            Console.WriteLine("\n--- REGISTRO DE NUEVO LIBRO ---");
                            Console.Write("Ingrese el código ISBN: ");
                            string isbn = Console.ReadLine().Trim();

                            // Verifico en mi conjunto si el ISBN ya fue registrado para evitar duplicidad
                            if (isbnsUnicos.Contains(isbn))
                            {
                                Console.WriteLine("\n[Error] Ya existe un libro registrado con este código ISBN.");
                            }
                            else
                            {
                                Console.Write("Ingrese el Título: ");
                                string titulo = Console.ReadLine().Trim();
                                Console.Write("Ingrese el Autor: ");
                                string autor = Console.ReadLine().Trim();
                                Console.Write("Ingrese la Categoría: ");
                                string categoria = Console.ReadLine().Trim();

                                // Añado el ISBN a mi conjunto de control de unicidad
                                isbnsUnicos.Add(isbn);

                                // Almaceno el par clave-valor en mi diccionario para un acceso directo
                                Libro nuevoLibro = new Libro(isbn, titulo, autor, categoria);
                                catalogoLibros.Add(isbn, nuevoLibro);

                                Console.WriteLine("\n[Éxito] Libro registrado correctamente en el sistema.");
                            }
                            break;

                        case 2:
                            Console.WriteLine("\n--- BÚSQUEDA DE LIBRO ---");
                            Console.Write("Ingrese el código ISBN a buscar: ");
                            string isbnBusqueda = Console.ReadLine().Trim();

                            // Busco directamente en mi diccionario usando la clave ISBN para optimizar el tiempo
                            if (catalogoLibros.ContainsKey(isbnBusqueda))
                            {
                                Console.WriteLine("\n[Resultado Encontrado]:");
                                Console.WriteLine(catalogoLibros[isbnBusqueda]);
                            }
                            else
                            {
                                Console.WriteLine("\n[Aviso] No se encontró ningún registro asociado a ese ISBN.");
                            }
                            break;

                        case 3:
                            Console.WriteLine("\n--- LISTADO GENERAL DE LIBROS ---");
                            if (catalogoLibros.Count == 0)
                            {
                                Console.WriteLine("El catálogo se encuentra vacío.");
                            }
                            else
                            {
                                // Recorro los valores almacenados en mi diccionario para mostrarlos en pantalla
                                foreach (var libro in catalogoLibros.Values)
                                {
                                    Console.WriteLine(libro);
                                }
                            }
                            break;

                        case 4:
                            Console.WriteLine("\nSaliendo del sistema...");
                            break;

                        default:
                            Console.WriteLine("\n[Error] Opción no válida, intente nuevamente.");
                            break;
                    }
                }
                else
                {
                    Console.WriteLine("\n[Error] Entrada inválida. Por favor, ingrese un número.");
                }

                if (opcion != 4)
                {
                    Console.WriteLine("\nPresione cualquier tecla para continuar...");
                    Console.ReadKey();
                }

            } while (opcion != 4);
        }
    }
}
