using System;
using Arquitectura3capas.Datos;
using Arquitectura3capas.Negocio;

namespace Arquitectura3capas.Presentacion
{
    internal static class Program
    {
        private static void Main()
        {
            var repository = new AlumnoRepository();
            var service = new AlumnoService(repository);

            while (true)
            {
                MostrarMenu();
                var opcion = Console.ReadLine()?.Trim();

                switch (opcion)
                {
                    case "1":
                        SolicitarYCrearAlumno(service);
                        break;
                    case "2":
                        MostrarAlumnos(service);
                        break;
                    case "0":
                        Console.WriteLine("Saliendo...");
                        return;
                    default:
                        Console.WriteLine("Opción no válida. Pulse una tecla para continuar...");
                        Console.ReadKey(true);
                        break;
                }
            }
        }

        private static void MostrarMenu()
        {
            Console.Clear();
            Console.WriteLine("=== Gestión de Alumnos ===");
            Console.WriteLine("1. Crear alumno");
            Console.WriteLine("2. Listar alumnos");
            Console.WriteLine("0. Salir");
            Console.Write("Seleccione una opción: ");
        }

        private static void SolicitarYCrearAlumno(AlumnoService service)
        {
            Console.Write("Nombre: ");
            var nombre = Console.ReadLine() ?? string.Empty;

            Console.Write("Edad: ");
            var edadInput = Console.ReadLine() ?? string.Empty;
            if (!int.TryParse(edadInput, out var edad))
            {
                Console.WriteLine("Edad inválida. Pulse una tecla para continuar...");
                Console.ReadKey(true);
                return;
            }

            var resultado = service.CrearAlumno(nombre, edad);
            Console.WriteLine(resultado.Message);
            Console.WriteLine("Pulse una tecla para continuar...");
            Console.ReadKey(true);
        }

        private static void MostrarAlumnos(AlumnoService service)
        {
            var alumnos = service.ListarAlumnos();
            Console.WriteLine();
            Console.WriteLine("Listado de alumnos:");
            var any = false;
            foreach (var a in alumnos)
            {
                Console.WriteLine(a);
                any = true;
            }

            if (!any)
            {
                Console.WriteLine("(No hay alumnos)");
            }

            Console.WriteLine();
            Console.WriteLine("Pulse una tecla para continuar...");
            Console.ReadKey(true);
        }
    }
}