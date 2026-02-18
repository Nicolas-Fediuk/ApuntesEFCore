 namespace EfApiPeliculas.Models
{
    public class Pelicula
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = null!;
        public bool EnCartelera { get; set; }
        public string PosterURL { get; set; } = null!;
        public DateTime FechaEstreno { get; set; }

        //Para establecer una relación de muchos a muchos con la entidad Genero, de forma Automatica
        public HashSet<Genero> Generos { get; set; }
        public HashSet<SalaDeCine> SalasDeCine { get; set; }
        public HashSet<PeliculaActor> PeliculaActores { get; set; }
    }
}
