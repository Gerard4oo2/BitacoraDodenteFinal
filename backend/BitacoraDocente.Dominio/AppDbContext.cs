using BitacoraDocente.Dominio.ConfiguracionDB;
using BitacoraDocente.Dominio.Modelo;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BitacoraDocente.Dominio
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfiguration(new EstudianteBD());
            modelBuilder.ApplyConfiguration(new AreaCurricularBD());
            modelBuilder.ApplyConfiguration(new PlanificacionBD());
            modelBuilder.ApplyConfiguration(new ObservacionBD());
            modelBuilder.ApplyConfiguration(new CompetenciaDB());
            modelBuilder.ApplyConfiguration(new CapacidadDB());
            modelBuilder.ApplyConfiguration(new DesempenioDB());
            modelBuilder.ApplyConfiguration(new AsistenciaDB());
            modelBuilder.ApplyConfiguration(new SesionDB());
            modelBuilder.ApplyConfiguration(new UnidadDidacticaDB());
        }

        public DbSet<Estudiante> Estudiantes { get; set; }
        public DbSet<AreaCurricular> AreasCurriculares { get; set; }
        public DbSet<Planificacion> Planificaciones { get; set; }
        public DbSet<Observacion> Observaciones { get; set; }
        public DbSet<Competencia> Competencias { get; set; }
        public DbSet<Capacidad> Capacidades { get; set; }
        public DbSet<Desempenio> Desempenios { get; set; }
        public DbSet<Asistencia> Asistencias { get; set; }
        public DbSet<Sesion> Sesiones { get; set; }
        public DbSet<UnidadDidactica> UnidadesDidacticas { get; set; }
    }
}
