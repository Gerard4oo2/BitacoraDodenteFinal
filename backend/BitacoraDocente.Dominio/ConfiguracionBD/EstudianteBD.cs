using BitacoraDocente.Dominio.Modelo;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BitacoraDocente.Dominio.ConfiguracionDB
{
    public class EstudianteBD : IEntityTypeConfiguration<Estudiante>
    {
        public void Configure(EntityTypeBuilder<Estudiante> builder)
        {
            builder.ToTable("estudiantes");
            builder.HasKey(e => e.EstudianteId);
            builder.Property(e => e.EstudianteId).HasColumnName("estudiante_id").ValueGeneratedOnAdd();
            builder.Property(e => e.TipoDocumento).HasColumnName("TipoDocumento").IsRequired();
            builder.Property(e => e.NumeroDocumento).HasColumnName("numero_documento").HasMaxLength(20).IsRequired();
            builder.Property(e => e.ApellidoPaterno).HasColumnName("apellido_paterno").HasMaxLength(50).IsRequired();
            builder.Property(e => e.ApellidoMaterno).HasColumnName("apellido_materno").HasMaxLength(50).IsRequired();
            builder.Property(e => e.Nombre).HasColumnName("nombre").HasMaxLength(50).IsRequired();
            builder.Property(e => e.FechaNacimiento).HasColumnName("fecha_nacimiento").IsRequired();
            builder.Property(e => e.Genero).HasColumnName("genero").IsRequired();
            builder.Property(e => e.NombreTutor).HasColumnName("nombre_tutor").HasMaxLength(100).IsRequired();
            builder.Property(e => e.TelefonoTutor).HasColumnName("telefono_tutor").HasMaxLength(15).IsRequired();
            builder.Property(e => e.EstaActivo).HasColumnName("esta_activo").IsRequired();

            // Creo un índice único basado en el tipo y número de documento del estudiante.
            builder.HasIndex(e => new { e.TipoDocumento, e.NumeroDocumento })
                   .HasDatabaseName("IX_Estudiante_Tipo_NumeroDocumento").IsUnique();

            // Indico que EstudianteId es una clave foránea en las relaciones con Asistencia, Desempenio y Observacion.
            builder.HasMany(e => e.Asistencias).WithOne(a => a.Estudiante)
                   .HasForeignKey(a => a.EstudianteId).OnDelete(DeleteBehavior.Cascade);
            builder.HasMany(e => e.Desempenios).WithOne(d => d.Estudiante)
                   .HasForeignKey(d => d.EstudianteId).OnDelete(DeleteBehavior.Cascade);
            builder.HasMany(e => e.Observaciones).WithOne(o => o.Estudiante)
                   .HasForeignKey(o => o.EstudianteId).OnDelete(DeleteBehavior.Cascade);
        }
    }
}
