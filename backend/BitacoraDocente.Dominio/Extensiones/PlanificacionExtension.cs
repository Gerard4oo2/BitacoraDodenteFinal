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
    public static class PlanificacionExtension
    {
        public static PlanificacionDto toDto(this Planificacion entidad)
        {
            PlanificacionDto dto = new PlanificacionDto();

            dto.PlanificacionId = entidad.PlanificacionId;
            dto.AreaCurricularId = entidad.AreaCurricularId;
            dto.AreaCurricular = new GeneralDto
            {
                Id = entidad.AreaCurricular.AreaCurricularId,
                Nombre = entidad.AreaCurricular.Nombre
            };
            dto.AnioEscolar = entidad.AnioEscolar;

            return dto;
        }

        public static Planificacion toEntidad(this PlanificacionDto dto)
        {
            var entidad = new Planificacion();

            entidad.PlanificacionId = dto.PlanificacionId;
            entidad.AreaCurricularId = dto.AreaCurricularId;
            entidad.AnioEscolar = dto.AnioEscolar;

            return entidad;
        }

        public static Planificacion toEntidadEnModificacion(this PlanificacionDto dto, Planificacion entidad)
        {
            entidad.AreaCurricularId = dto.AreaCurricularId;
            entidad.AnioEscolar = dto.AnioEscolar;

            return entidad;
        }
    }
}
