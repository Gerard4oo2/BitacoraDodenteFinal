using BitacoraDocente.Intercambio.Dto.General;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BitacoraDocente.Intercambio.Dto
{
    public class SesionDto
    {
        public int SesionId { get; set; }
        public int UnidadDidacticaId { get; set; }
        public int CompetenciaId { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public DateOnly Fecha { get; set; }
        public string Proposito { get; set; } = string.Empty;
    }
}
