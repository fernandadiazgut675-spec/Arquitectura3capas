using System;
using System.Collections.Generic;
using System.Linq;
using Arquitectura3capas.Model;

namespace Arquitectura3capas.Datos
{
    internal class AlumnoRepository : IAlumnoRepository
    {
        private readonly List<Alumno> _storage = new();
        private int _nextId = 1;

        public Alumno Add(Alumno alumno)
        {
            alumno.Id = _nextId++;
            _storage.Add(alumno);
            return alumno;
        }

        public IEnumerable<Alumno> GetAll()
        {
            // Devuelve una copia para evitar modificaciones externas al almacenamiento interno
            return _storage.ToList();
        }

        public Alumno? GetByName(string nombre)
        {
            return _storage.FirstOrDefault(a => string.Equals(a.Nombre, nombre, StringComparison.OrdinalIgnoreCase));
        }
    }
}
