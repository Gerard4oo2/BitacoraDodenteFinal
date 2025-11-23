using BitacoraDocente.Intercambio.Dto.General;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BitacoraDocente.Intercambio.Dto
{
    public class AsistenciaDto
    {
        public int AsistenciaId { get; set; }
        public int EstudianteId { get; set; }
        public int SesionId { get; set; }
        public GeneralDto? Estado { get; set; }

    }
}
