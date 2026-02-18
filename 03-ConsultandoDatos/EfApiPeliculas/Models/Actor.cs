using System.ComponentModel.DataAnnotations.Schema;

namespace EfApiPeliculas.Models
{
    public class Actor
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string? Bibliografia { get; set; }
        //Para definir el tipo de dato en la base de datos
        //[Column(TypeName="Date")]
        public DateTime? FechaNacimiento { get; set; }
        public HashSet<PeliculaActor> PeliculaActores { get; set; }
    }
}
