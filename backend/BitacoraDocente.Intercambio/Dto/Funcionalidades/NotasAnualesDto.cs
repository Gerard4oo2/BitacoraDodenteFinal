using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BitacoraDocente.Intercambio.Dto.Funcionalidades
{
    public class NotasAnualesDto
    {
        public int AnioEscolar { get; set; }
        public List<NotaPlanificacionDto> Planificaciones { get; set; } = new();
    }
}
