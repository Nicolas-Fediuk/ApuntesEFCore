using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Reflection.Emit;

namespace EfApiPeliculas.Models.Configuraciones
{
    public class CineOfertaConfig : IEntityTypeConfiguration<CineOferta>
    {
        public void Configure(EntityTypeBuilder<CineOferta> builder)
        {
            builder.Property(c => c.PorcentajeDescuento).HasPrecision(5, 2);

            //modelBuilder.Entity<CineOferta>().Property(p => p.FechaInicio).HasColumnType("Date");

            //modelBuilder.Entity<CineOferta>().Property(p => p.FechaFin).HasColumnType("Date");
        }
    }
}

