using System.Collections.Generic;
using Arquitectura3capas.Model;
using Arquitectura3capas.Datos;

namespace Arquitectura3capas.Negocio
{
    internal class OperationResult
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public Alumno? Data { get; set; }
    }

    internal class AlumnoService
    {
        private readonly IAlumnoRepository _repository;

        public AlumnoService(IAlumnoRepository repository)
        {
            _repository = repository;
        }

        // Valida y aplica reglas de negocio antes de delegar a la capa de datos
        public OperationResult CrearAlumno(string nombre, string matricula)
        {
            if (string.IsNullOrWhiteSpace(nombre))
            {
                return new OperationResult { Success = false, Message = "El nombre no puede estar vacío." };
            }

            if (string.IsNullOrWhiteSpace(matricula))
            {
                return new OperationResult { Success = false, Message = "La matrícula no puede estar vacía." };
            }

            if (_repository.GetByMatricula(matricula) != null)
            {
                return new OperationResult { Success = false, Message = "Ya existe un alumno con esa matrícula." };
            }

            var alumno = new Alumno
            {
                Nombre = nombre.Trim(),
                Matricula = matricula.Trim()
            };

            var creado = _repository.Add(alumno);

            return new OperationResult { Success = true, Message = "Alumno creado correctamente.", Data = creado };
        }

        // Decide si la operación de listado es válida (aquí siempre lo es) y pide los datos a la capa de datos
        public IEnumerable<Alumno> ListarAlumnos()
        {
            return _repository.GetAll();
        }
    }
}
