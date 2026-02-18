using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Reflection.Emit;

namespace EfApiPeliculas.Models.Configuraciones
{
    public class PeliculaConfig : IEntityTypeConfiguration<Pelicula>
    {
        public void Configure(EntityTypeBuilder<Pelicula> builder)
        {
           builder.Property(p => p.Titulo).IsRequired().HasMaxLength(250);

            //modelBuilder.Entity<Pelicula>().Property(p => p.FechaEstreno).HasColumnType("Date");
           builder.Property(p => p.PosterURL).HasMaxLength(500).IsUnicode(false);
        }
    }
}
