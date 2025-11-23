using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BitacoraDocente.Intercambio.Dto.Funcionalidades
{
    public class NotaPlanificacionDto
    {
        public int PlanificacionId { get; set; }
        public string AreaCurricular { get; set; } = string.Empty;
        public NotaResumenDto Nota { get; set; } = new NotaResumenDto();
    }
}
