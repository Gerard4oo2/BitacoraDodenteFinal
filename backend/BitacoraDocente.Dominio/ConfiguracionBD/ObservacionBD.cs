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
    public class ObservacionBD : IEntityTypeConfiguration<Observacion>
    {
        public void Configure(EntityTypeBuilder<Observacion> builder)
        {
            builder.ToTable("observaciones");
            builder.HasKey(o => o.ObservacionId);
            builder.Property(o => o.ObservacionId).HasColumnName("observacion_id").ValueGeneratedOnAdd();
            builder.Property(o => o.EstudianteId).HasColumnName("estudiante_id").IsRequired();
            builder.Property(o => o.Texto).HasColumnName("texto").HasMaxLength(500).IsRequired();

            // Índice para optimizar consultas por EstudianteId
            builder.HasIndex(o => o.EstudianteId).HasDatabaseName("IX_Observaciones_EstudianteId");
        }
    }
}

