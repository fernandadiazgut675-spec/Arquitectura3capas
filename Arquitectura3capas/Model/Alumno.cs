using System;

namespace Arquitectura3capas.Model
{
    internal class Alumno
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public int Edad { get; set; }

        public override string ToString()
        {
            return $"[{Id}] {Nombre} ({Edad} años)";
        }
    }
}
