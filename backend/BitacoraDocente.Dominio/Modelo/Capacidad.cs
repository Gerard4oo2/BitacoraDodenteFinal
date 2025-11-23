using BitacoraDocente.Dominio.Utilidades;
using BitacoraDocente.Intercambio.Dto.General;
using System;
using System.Collections.Generic;

namespace BitacoraDocente.Dominio.Modelo
{
    public class Capacidad
    {
        public int CapacidadId { get; set; }

        // FK hacia Competencia
        public int CompetenciaId { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;

        // Relaci�n: una Capacidad pertenece a una Competencia
        public virtual Competencia Competencia { get; set; } = new Competencia();
        public ICollection<Desempenio> Desempenios { get; set; } = new List<Desempenio>();

        public ResultadoOperacion<bool> Validar()
        {
            var respuesta = EntidadValidador.ValidarCamposRequeridos(this);
            return respuesta;
        }
    }
}
