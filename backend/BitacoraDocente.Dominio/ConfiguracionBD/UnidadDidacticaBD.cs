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
    public class UnidadDidacticaDB : IEntityTypeConfiguration<UnidadDidactica>
    {
        public void Configure(EntityTypeBuilder<UnidadDidactica> builder)
        {
            builder.ToTable("unidades_didacticas");
            builder.HasKey(u => u.UnidadDidacticaId);
            builder.Property(u => u.UnidadDidacticaId).HasColumnName("unidad_didactica_id").ValueGeneratedOnAdd();
            builder.Property(u => u.PlanificacionId).HasColumnName("planificacion_id").IsRequired();
            builder.Property(u => u.Titulo).HasColumnName("titulo").HasMaxLength(150).IsRequired();

            // Índice para optimizar consultas por PlanificacionId
            builder.HasIndex(u => u.PlanificacionId).HasDatabaseName("IX_UnidadDidactica_PlanificacionId");

            // Indico que UnidadDidacticaId es una clave foránea en la relación con Sesion
            builder.HasMany(u => u.Sesiones).WithOne(s => s.UnidadDidactica)
                   .HasForeignKey(s => s.UnidadDidacticaId).OnDelete(DeleteBehavior.Cascade);
        }
    }
}