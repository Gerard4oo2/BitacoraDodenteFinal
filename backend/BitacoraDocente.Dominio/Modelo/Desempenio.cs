using BitacoraDocente.Dominio.Utilidades;
using BitacoraDocente.Intercambio.Dto.General;
using System;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Collections.Specialized.BitVector32;

namespace BitacoraDocente.Dominio.Modelo
{
    public class Desempenio
    {
        public int DesempenioId { get; set; }
        public int CapacidadId { get; set; }
        public int EstudianteId { get; set; }
        public int SesionId { get; set; }
        public bool EstaLogrado { get; set; }
        public virtual Estudiante Estudiante { get; set; } = new Estudiante();
        public virtual Capacidad Capacidad { get; set; } = new Capacidad();
        public virtual Sesion Sesion { get; set; } = new Sesion();

        public ResultadoOperacion<bool> Validar()
        {
            var respuesta = EntidadValidador.ValidarCamposRequeridos(this);
            return respuesta;
        }
    }
}
