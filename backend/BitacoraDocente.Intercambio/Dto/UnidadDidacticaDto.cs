using BitacoraDocente.Intercambio.Dto.General;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Collections.Specialized.BitVector32;

namespace BitacoraDocente.Intercambio.Dto
{
    public class UnidadDidacticaDto
    {
        public int UnidadDidacticaId { get; set; }
        public int PlanificacionId { get; set; }
        public string Titulo { get; set; } = string.Empty;
    }
}
