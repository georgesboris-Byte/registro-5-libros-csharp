using System;
using System.Text;

namespace RegistrosLibros
{
    // =============================================================
    //  PARTE 1: Inicio y clase Libros
    // =============================================================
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
            return $"  --- Libro {numeroLibro} ---\n" +
                   $"  Código: {Codigo}\n" +
                   $"  Título: {Titulo}\n" +
                   $"  Autor: {Autor}\n" +
                   $"  Año: {Anio}\n" +
                   $"  Editorial: {Editorial}\n" +
                   $"  Número de páginas: {NumeroPaginas}";
        }
    }

    internal class Program
    {
        const int CANTIDAD_LIBROS = 5;

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.Title = "Registro de Libros";

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("  ╔══════════════════════════════════════════════╗");
            Console.WriteLine("  ║          REGISTRO DE 5 LIBROS (POO)          ║");
            Console.WriteLine("  ╚══════════════════════════════════════════════╝");
            Console.ResetColor();
            Console.WriteLine();

            // =========================================================
            //  PARTE 2: Arreglo de 5 objetos y captura por teclado
            // =========================================================
            Libros[] biblioteca = new Libros[CANTIDAD_LIBROS];

            for (int i = 0; i < biblioteca.Length; i++)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"  Ingresando datos del Libro {i + 1}:");
                Console.ResetColor();

                Libros libro = new Libros();

                Console.Write("  Código: ");
                libro.Codigo = Console.ReadLine() ?? "";

                Console.Write("  Título: ");
                libro.Titulo = Console.ReadLine() ?? "";

                Console.Write("  Autor: ");
                libro.Autor = Console.ReadLine() ?? "";
                int anio;
                Console.Write("  Año: ");
                string entradaAnio = Console.ReadLine() ?? "0";
                while (!int.TryParse(entradaAnio, out anio) || anio <= 0)
                {
                    Console.Write("  Año inválido. Por favor, ingrese un año válido: ");
                    entradaAnio = Console.ReadLine() ?? "0";
                }
                libro.Anio = anio;
                Console.Write("  Editorial: ");
                libro.Editorial = Console.ReadLine() ?? "";
                int paginas;
                Console.Write("  Número de páginas: ");
                string entradaPaginas = Console.ReadLine() ?? "0";
                while (!int.TryParse(entradaPaginas, out paginas) || paginas <= 0)
                {
                    Console.Write("  Número de páginas inválido. Por favor, ingrese un número válido: ");
                    entradaPaginas = Console.ReadLine() ?? "0";
                }
                libro.NumeroPaginas = paginas;

                biblioteca[i] = libro;
                Console.WriteLine();
            }

            // =========================================================
            //  PENDIENTE PARA LOS DEMÁS INTEGRANTES:
            //  - Validaciones seguras y detalles visuales
            //  - Mostrar todos los libros en pantalla ("Libro 1", etc.)
            //  - Guardar en archivo .txt y mostrar la ruta
            //  - Capturas, README.md y PDF final
            // =========================================================
        }
    }
}
