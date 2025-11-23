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
    public class CompetenciaDB : IEntityTypeConfiguration<Competencia>
    {
        public void Configure(EntityTypeBuilder<Competencia> builder)
        {
            builder.ToTable("competencias");

            builder.HasKey(c => c.CompetenciaId);
            builder.Property(c => c.CompetenciaId).HasColumnName("competencia_id").ValueGeneratedOnAdd();
            builder.Property(c => c.AreaCurricularId).HasColumnName("area_curricular_id").IsRequired();
            builder.Property(c => c.Nombre).HasColumnName("nombre").HasMaxLength(30).IsRequired();
            builder.Property(c => c.Descripcion).HasColumnName("descripcion").HasMaxLength(100).IsRequired();
            builder.Property(c => c.EsTransversal).HasColumnName("es_transversal").IsRequired();

            // Índice para optimizar consultas por AreaId
            builder.HasIndex(c => c.AreaCurricularId).HasDatabaseName("IX_Competencias_AreaCurricularId");

            // Indico que CompetenciaId es una clave foránea en la relación con Capacidad
            builder.HasMany(c => c.Capacidades).WithOne(cap => cap.Competencia)
                   .HasForeignKey(cap => cap.CompetenciaId).OnDelete(DeleteBehavior.Cascade);
        }
    }
}
