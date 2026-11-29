
using System;
using System.IO;
using System.Text;

namespace RegistrosLibros
{
    internal class Libros
    {
        public string Codigo { get; set; } = "";
        public string Titulo { get; set; } = "";
        public string Autor { get; set; } = "";
        public int Anio { get; set; }
        public string Editorial { get; set; } = "";
        public int NumeroPaginas { get; set; }

        public string FormatearInfo(int numeroLibro)
        {
            return $"--- Libro {numeroLibro} ---\n" +
                   $"Código: {Codigo}\n" +
                   $"Título: {Titulo}\n" +
                   $"Autor: {Autor}\n" +
                   $"Año: {Anio}\n" +
                   $"Editorial: {Editorial}\n" +
                   $"Número de páginas: {NumeroPaginas}";
        }
    }

    internal class Program
    {
        private const int CANTIDAD_LIBROS = 5;

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.WriteLine("REGISTRO DE 5 LIBROS");

            Libros[] biblioteca = new Libros[CANTIDAD_LIBROS];

            for (int i = 0; i < biblioteca.Length; i++)
            {
                Console.WriteLine($"Ingrese los datos del libro {i + 1}");

                Libros libro = new Libros();

                libro.Codigo = LeerTexto("Código: ");
                libro.Titulo = LeerTexto("Título: ");
                libro.Autor = LeerTexto("Autor: ");
                libro.Anio = LeerEnteroPositivo("Año: ");
                libro.Editorial = LeerTexto("Editorial: ");
                libro.NumeroPaginas = LeerEnteroPositivo("Número de páginas: ");

                biblioteca[i] = libro;
                Console.WriteLine();
            }

            StringBuilder contenido = new StringBuilder();
            contenido.AppendLine("REGISTRO DE 5 LIBROS");

            Console.WriteLine("\nLIBROS REGISTRADOS");

            for (int i = 0; i < biblioteca.Length; i++)
            {
                string informacion = biblioteca[i].FormatearInfo(i + 1);

                Console.WriteLine(informacion);
                Console.WriteLine();

                contenido.AppendLine(informacion);
                contenido.AppendLine();
            }

            string rutaArchivo = Path.Combine(
                AppContext.BaseDirectory,
                "LibrosRegistrados.txt"
            );

            try
            {
                File.WriteAllText(rutaArchivo, contenido.ToString(), Encoding.UTF8);

                Console.WriteLine("Los libros se guardaron correctamente.");
                Console.WriteLine($"Archivo: {rutaArchivo}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al guardar: {ex.Message}");
            }

            Console.WriteLine("\nPresione una tecla para salir...");
            Console.ReadKey();
        }

        private static string LeerTexto(string mensaje)
        {
            string? valor;

            do
            {
                Console.Write(mensaje);
                valor = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(valor))
                {
                    Console.WriteLine("Este campo no puede quedar vacío.");
                }
            }
            while (string.IsNullOrWhiteSpace(valor));

            return valor.Trim();
        }

        private static int LeerEnteroPositivo(string mensaje)
        {
            int valor;

            Console.Write(mensaje);

            while (!int.TryParse(Console.ReadLine(), out valor) || valor <= 0)
            {
                Console.Write("Ingrese un número válido mayor que cero: ");
            }

            return valor;
        }
    }
}
