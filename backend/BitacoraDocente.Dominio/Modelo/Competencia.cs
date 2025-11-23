using BitacoraDocente.Dominio.Utilidades;
using BitacoraDocente.Intercambio.Dto.General;
using System;
using System.Collections.Generic;

namespace BitacoraDocente.Dominio.Modelo
{
    public class Competencia
    {
        public int CompetenciaId { get; set; }
        public int AreaCurricularId { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public bool EsTransversal { get; set; }

        public virtual AreaCurricular AreaCurricular { get; set; } = new AreaCurricular();
        public virtual ICollection<Capacidad> Capacidades { get; set; } = new List<Capacidad>();

        public ResultadoOperacion<bool> Validar()
        {
            var respuesta = EntidadValidador.ValidarCamposRequeridos(this);
            return respuesta;
        }
    }
}
