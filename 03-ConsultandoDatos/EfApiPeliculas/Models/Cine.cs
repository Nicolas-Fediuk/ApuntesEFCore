using Microsoft.EntityFrameworkCore;
using NetTopologySuite.Geometries;

namespace EfApiPeliculas.Models
{
    public class Cine
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        //para definir la precisión y escala de un decimal
        //[Precision(precision: 9, scale: 2)]
        public Point Ubicacion { get; set; } = null!;

        //propiedad de navegación, permite acceder a la oferta del cine, relación uno a uno
        public CineOferta? CineOferta { get; set; }

        //Nos permite acceder a una coleccion de salas de cine, relación uno a muchos
        //HashSet es mas rapido, pero no ordena. Se peude usar List
        public HashSet<SalaDeCine> SalasDeCine { get; set; }
    }
}
