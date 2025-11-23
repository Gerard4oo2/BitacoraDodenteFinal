using BitacoraDocente.Intercambio.Dto.General;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BitacoraDocente.Intercambio.Dto.Funcionalidades
{
    public class EstudianteResumenDto : EstudianteDto
    {
        public AsistenciaResumenDto Asistencias { get; set; } = new AsistenciaResumenDto();
        public NotaResumenDto Notas { get; set; } = new NotaResumenDto();
    }
}
