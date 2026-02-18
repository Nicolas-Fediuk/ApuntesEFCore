using System;
using System.Collections.Generic;
using System.Text;

namespace Introduccion
{
    public class Persona
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = null!;
        public DateTime FechaNacimiento { get; set; }
    }
}
