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
    public class CapacidadDB : IEntityTypeConfiguration<Capacidad>
    {
        public void Configure(EntityTypeBuilder<Capacidad> builder)
        {
            builder.ToTable("capacidades");
            builder.HasKey(c => c.CapacidadId);
            builder.Property(c => c.CapacidadId).HasColumnName("capacidad_id").ValueGeneratedOnAdd();
            builder.Property(c => c.CompetenciaId).HasColumnName("competencia_id").IsRequired();
            builder.Property(c => c.Nombre).HasColumnName("nombre").HasMaxLength(30).IsRequired();
            builder.Property(c => c.Descripcion).HasColumnName("descripcion").HasMaxLength(100).IsRequired();

            // Índice para optimizar consultas por CompetenciaId
            builder.HasIndex(c => c.CompetenciaId).HasDatabaseName("IX_Capacidades_CompetenciaId");

            // Indico que CapacidadId es una clave foránea en Desempenio.
            builder.HasMany(c => c.Desempenios).WithOne(d => d.Capacidad)
                .HasForeignKey(d => d.CapacidadId).OnDelete(DeleteBehavior.Cascade);
        }
    }
}
