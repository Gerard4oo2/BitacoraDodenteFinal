using BitacoraDocente.Dominio.Modelo;
using BitacoraDocente.Intercambio.Dto;
using BitacoraDocente.Intercambio.Dto.General;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BitacoraDocente.Dominio.Extensiones
{
    public static class ObservacionExtension
    {
        public static ObservacionDto toDto(this Observacion entidad)
        {
            ObservacionDto dto = new ObservacionDto();

            dto.ObservacionId = entidad.ObservacionId;
            dto.EstudianteId = entidad.EstudianteId;
            dto.Texto = entidad.Texto;

            return dto;
        }

        public static Observacion toEntidadEnModificacion(this ObservacionDto dto, Observacion entidad)
        {
            entidad.Texto = dto.Texto;
            entidad.EstudianteId = dto.EstudianteId;

            return entidad;
        }

        public static Observacion toEntidad(this ObservacionDto dto)
        {
            var entidad = new Observacion();

            entidad.ObservacionId = dto.ObservacionId;
            entidad.EstudianteId = dto.EstudianteId;
            entidad.Texto = dto.Texto;

            return entidad;
        }
    }
}
