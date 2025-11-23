using BitacoraDocente.Dominio.Modelo;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BitacoraDocente.Dominio.ConfiguracionDB
{
    public class PlanificacionBD : IEntityTypeConfiguration<Planificacion>
    {
        public void Configure(EntityTypeBuilder<Planificacion> builder)
        {
            builder.ToTable("planificaciones");
            builder.HasKey(p => p.PlanificacionId);
            builder.Property(p => p.PlanificacionId).HasColumnName("planificacion_id").ValueGeneratedOnAdd();
            builder.Property(p => p.AreaCurricularId).HasColumnName("area_curricular_id").IsRequired();
            builder.Property(p => p.AnioEscolar).HasColumnName("anio_escolar").IsRequired();

            // Creo un índice compuesto basado en AreaCurricularId y AnioEscolar.
            builder.HasIndex(p => new { p.AreaCurricularId, p.AnioEscolar })
                   .HasDatabaseName("IX_Planificacion_AreaCurricular_AnioEscolar");

            // Indico que PlanficacionId es una clave foranea en la entidad Unidades.
            builder.HasMany(p => p.UnidadesDidacticas).WithOne(u => u.Planificacion)
                   .HasForeignKey(u => u.PlanificacionId).OnDelete(DeleteBehavior.Cascade);
        }
    }
}
