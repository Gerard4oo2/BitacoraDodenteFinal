using BitacoraDocente.Dominio.Modelo;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;

namespace BitacoraDocente.Dominio.ConfiguracionDB
{
    public class AsistenciaDB : IEntityTypeConfiguration<Asistencia>
    {
        public void Configure(EntityTypeBuilder<Asistencia> builder)
        {
            builder.ToTable("asistencias");
            builder.HasKey(a => a.AsistenciaId);
            builder.Property(a => a.AsistenciaId).HasColumnName("asistencia_id").ValueGeneratedOnAdd();
            builder.Property(a => a.EstudianteId).HasColumnName("estudiante_id").IsRequired();
            builder.Property(a => a.SesionId).HasColumnName("sesion_id").IsRequired();
            builder.Property(a => a.Estado).HasColumnName("estado").IsRequired();

            // Índice para optimizar consultas por EstudianteId
            builder.HasIndex(a => a.EstudianteId).HasDatabaseName("IX_Asistencias_EstudianteId");
        }
    }
}