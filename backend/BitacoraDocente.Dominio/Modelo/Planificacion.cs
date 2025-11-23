using BitacoraDocente.Dominio.Utilidades;
using BitacoraDocente.Intercambio.Dto.General;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BitacoraDocente.Dominio.Modelo
{
    public class Planificacion
    {
        public int PlanificacionId { get; set; }
        public int AreaCurricularId { get; set; }
        public int AnioEscolar { get; set; }
        public virtual AreaCurricular AreaCurricular { get; set; } = new AreaCurricular();
        public virtual ICollection<UnidadDidactica> UnidadesDidacticas { get; set; } = new List<UnidadDidactica>();
        public ResultadoOperacion<bool> Validar()
        {
            var respuesta = EntidadValidador.ValidarCamposRequeridos(this);
            return respuesta;
        }
    }
}
