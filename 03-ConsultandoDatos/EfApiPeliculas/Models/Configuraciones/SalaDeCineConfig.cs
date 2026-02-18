using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Reflection.Emit;

namespace EfApiPeliculas.Models.Configuraciones
{
    public class SalaDeCineConfig : IEntityTypeConfiguration<SalaDeCine>
    {
        public void Configure(EntityTypeBuilder<SalaDeCine> builder)
        {
            builder.Property(c => c.Precio).HasPrecision(9, 2);

            //Para establecer un valor por defecto
            builder.Property(s => s.TipoSalaDeCine).HasDefaultValue(TipoSalaDeCine.dosDimesiones);
        }
    }
}
