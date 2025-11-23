using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BitacoraDocente.Intercambio.Dto.Funcionalidades
{
    public class AsistenciaResumenDto
    {
        public int TotalSesiones { get; set; }
        public int Asistencias { get; set; }
        public int Tardanzas { get; set; }
        public int TardanzasJustificadas { get; set; }
        public int Faltas { get; set; }
        public int FaltasJustificadas { get; set; }
        public int SinAsitencia { get; set; }
        public double PorcentajeAsistencia { get; set; }
        public double PorcentajeFalta { get; set; }
    }
}
