using EfApiPeliculas.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Reflection.Emit;

namespace EfApiPeliculas.Models.Configuraciones
{
    public class ActorConfig : IEntityTypeConfiguration<Actor>
    {
        public void Configure(EntityTypeBuilder<Actor> builder)
        {
            builder.Property(a => a.Nombre).IsRequired().HasMaxLength(150);

            //builder.Property(a => a.FechaNacimiento).HasColumnType("Date");
        }
    }
}



