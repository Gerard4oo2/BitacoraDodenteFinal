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
    public class SesionDB : IEntityTypeConfiguration<Sesion>
    {
        public void Configure(EntityTypeBuilder<Sesion> builder)
        {
            builder.ToTable("sesiones");
            builder.HasKey(s => s.SesionId);
            builder.Property(s => s.SesionId).HasColumnName("sesion_id").ValueGeneratedOnAdd();
            builder.Property(s => s.UnidadDidacticaId).HasColumnName("unidad_didactica_id").IsRequired();
            builder.Property(s => s.CompetenciaId).HasColumnName("competencia_id").IsRequired();
            builder.Property(s => s.Titulo).HasColumnName("titulo").HasMaxLength(150).IsRequired();
            builder.Property(s => s.Fecha).HasColumnName("fecha").IsRequired();
            builder.Property(s => s.Proposito).HasColumnName("proposito").HasMaxLength(500).IsRequired();

            // Índice para optimizar consultas por UnidadId
            builder.HasIndex(s => s.UnidadDidacticaId).HasDatabaseName("IX_Sesiones_UnidadId");

            // Indico que SesionId es una clave foránea en Desempenio y Asistencia
            builder.HasMany(s => s.Desempenios).WithOne(d => d.Sesion)
                .HasForeignKey(d => d.SesionId).OnDelete(DeleteBehavior.Cascade);
            builder.HasMany(s => s.Asistencias).WithOne(a => a.Sesion)
                .HasForeignKey(a => a.SesionId).OnDelete(DeleteBehavior.Cascade);
        }
    }
}

