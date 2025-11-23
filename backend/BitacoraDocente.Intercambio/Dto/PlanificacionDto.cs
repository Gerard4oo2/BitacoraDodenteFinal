using BitacoraDocente.Intercambio.Dto.General;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BitacoraDocente.Intercambio.Dto
{
    public class PlanificacionDto
    {
        public int PlanificacionId { get; set; }
        public int AreaCurricularId { get; set; }
        public GeneralDto AreaCurricular { get; set; } = new GeneralDto();
        public int AnioEscolar { get; set; }
    }
}
