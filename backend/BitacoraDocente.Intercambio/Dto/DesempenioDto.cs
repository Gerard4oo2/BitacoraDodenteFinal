using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BitacoraDocente.Intercambio.Dto
{
    public class DesempenioDto
    {
        public int DesempenioId { get; set; }
        public int CapacidadId { get; set; }
        public int EstudianteId { get; set; }
        public int SesionId { get; set; }
        public bool EstaLogrado { get; set; }
    }
}