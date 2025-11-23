using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BitacoraDocente.Dominio.Modelo
{
    public class CompetenciaSesion
    {
        public int CompetenciaSesionId { get; set; }
        public int CompetenciaId { get; set; }
        public int SesionId { get; set; }
        public virtual Competencia Competencia { get; set; } = new Competencia();
        public virtual Sesion Sesion { get; set; } = new Sesion();
    }
}
