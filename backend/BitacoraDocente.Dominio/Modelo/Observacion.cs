using BitacoraDocente.Comun.Enumeracion;
using BitacoraDocente.Dominio.Utilidades;
using BitacoraDocente.Intercambio.Dto.General;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BitacoraDocente.Dominio.Modelo
{
    public class Observacion
    {
        public int ObservacionId { get; set; }
        public int EstudianteId { get; set; }
        public virtual Estudiante Estudiante { get; set; } = new Estudiante();
        public string Texto { get; set; } = string.Empty;
    }
}
