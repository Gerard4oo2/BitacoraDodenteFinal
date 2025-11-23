using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BitacoraDocente.Intercambio.Dto.Funcionalidades
{
    public class NotaResumenDto
    {
        public string PromedioFinal { get; set; } = string.Empty;
        public List<NotaDetalleDto> Detalle { get; set; } = new();
    }
}
