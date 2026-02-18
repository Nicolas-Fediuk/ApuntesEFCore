using EfApiPeliculas.Models;
using EfApiPeliculas.Models.Configuraciones;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace EfApiPeliculas
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
        {
            //para establecer una convención global para todas las propiedades de tipo DateTime
            configurationBuilder.Properties<DateTime>().HaveColumnType("date");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            //Para aplicar todas las configuraciones del Assembly actual, de la carpeta Configuraciones
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());


            //para establecer la llave primaria cuando no se usa la convención de nombres
            //modelBuilder.Entity<Genero>().HasKey(g => g.Identificador);

            //para establecer la longitud máxima de una cadena y Para que no sea nulo
            //modelBuilder.Entity<Genero>().Property(g => g.Nombre)
            //.HasMaxLength(150)
            //.IsRequired();
            //para cambiar el nombre de la columna en la base de datos
            //.HasColumnName("NombreGenero");

            //Para cambiar el nombre de la columna en la base de datos
            //modelBuilder.Entity<Genero>().ToTable("TablaGeneros", "peliculas");

            //Aplicar configuraciones desde clases separadas
            //modelBuilder.ApplyConfiguration(new GeneroConfig());
            //modelBuilder.ApplyConfiguration(new ActorConfig());


            //modelBuilder.Entity<Actor>().Property(a => a.Nombre).IsRequired().HasMaxLength(150);

            //modelBuilder.Entity<Actor>().Property(a => a.FechaNacimiento).HasColumnType("Date");

            //modelBuilder.Entity<Cine>().Property(c => c.Nombre).IsRequired().HasMaxLength(150);

            //modelBuilder.Entity<Pelicula>().Property(p => p.Titulo).IsRequired().HasMaxLength(250);

            //modelBuilder.Entity<Pelicula>().Property(p => p.FechaEstreno).HasColumnType("Date");

            //IsUnicode(false): para indicar que la cadena no es Unicode. Para que no acepte caracteres especiales
            //modelBuilder.Entity<Pelicula>().Property(p => p.PosterURL).HasMaxLength(500).IsUnicode(false);

            //modelBuilder.Entity<CineOferta>().Property(c => c.PorcentajeDescuento).HasPrecision(5, 2);

            //modelBuilder.Entity<CineOferta>().Property(p => p.FechaInicio).HasColumnType("Date");

            //modelBuilder.Entity<CineOferta>().Property(p => p.FechaFin).HasColumnType("Date");

            //modelBuilder.Entity<SalaDeCine>().Property(c => c.Precio).HasPrecision(9, 2);

            //Para establecer un valor por defecto
            //modelBuilder.Entity<SalaDeCine>().Property(s => s.TipoSalaDeCine).HasDefaultValue(TipoSalaDeCine.dosDimesiones);

            //Configuración de la tabla intermedia para la relación muchos a muchos entre Películas y Actores, y clave primaria compuesta
            //modelBuilder.Entity<PeliculaActor>().HasKey(pa => new { pa.PeliculaId, pa.ActorId });

            //modelBuilder.Entity<PeliculaActor>().Property(pa => pa.Personaje).HasMaxLength(150);

            //Para establecer un valor por defecto usando SQL Server
            //.hasDefaultValueSql("GETDATE()");
        }

        public DbSet<Genero> Generos { get; set; }
        public DbSet<Actor> Actores { get; set; }
        public DbSet<Cine> Cines { get; set; }
        public DbSet<Pelicula> Peliculas { get; set; }
        public DbSet<CineOferta> CinesOfertas { get; set;}
        public DbSet<SalaDeCine> SalasDeCine { get; set; }

        public DbSet<PeliculaActor> PeliculaActores { get; set; }

    }
}
