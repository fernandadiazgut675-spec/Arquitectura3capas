using System.Collections.Generic;
using Arquitectura3capas.Model;

namespace Arquitectura3capas.Datos
{
    internal interface IAlumnoRepository
    {
        Alumno Add(Alumno alumno);
        IEnumerable<Alumno> GetAll();
        Alumno? GetByName(string nombre);
    }
}
