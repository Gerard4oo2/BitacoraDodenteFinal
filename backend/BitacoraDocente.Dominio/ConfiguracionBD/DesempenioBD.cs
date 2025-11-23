using BitacoraDocente.Dominio.Modelo;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;

namespace BitacoraDocente.Dominio.ConfiguracionDB
{
    public class DesempenioDB : IEntityTypeConfiguration<Desempenio>
    {
        public void Configure(EntityTypeBuilder<Desempenio> builder)
        {
            builder.ToTable("desempenios");
            builder.HasKey(d => d.DesempenioId);
            builder.Property(d => d.DesempenioId).HasColumnName("desempenio_id").ValueGeneratedOnAdd();
            builder.Property(d => d.CapacidadId).HasColumnName("capacidad_id").IsRequired();
            builder.Property(d => d.EstudianteId).HasColumnName("estudiante_id").IsRequired();
            builder.Property(d => d.SesionId).HasColumnName("sesion_id").IsRequired();
            builder.Property(d => d.EstaLogrado).HasColumnName("esta_logrado").IsRequired();

            // Índice para optimizar consultas por estudiante y sesión
            builder.HasIndex(d => new { d.EstudianteId, d.SesionId }).HasDatabaseName("IX_Estudiante_Sesion");
        }
    }
}