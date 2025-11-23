using BitacoraDocente.Dominio.Utilidades;
using BitacoraDocente.Intercambio.Dto.General;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BitacoraDocente.Dominio.Modelo
{
    public class Sesion
    {
        public int SesionId { get; set; }
        public int UnidadDidacticaId { get; set; }
        public int CompetenciaId { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public DateOnly Fecha { get; set; }
        public string Proposito { get; set; } = string.Empty;
        public virtual UnidadDidactica UnidadDidactica { get; set; } = new UnidadDidactica();
        public ICollection<Desempenio> Desempenios { get; set; } = new List<Desempenio>();
        public ICollection<Asistencia> Asistencias { get; set; } = new List<Asistencia>();
        public ResultadoOperacion<bool> Validar()
        {
            var respuesta = EntidadValidador.ValidarCamposRequeridos(this);
            return respuesta;
        }
    }
}