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
    public static class CompetenciaExtension
    {
        public static CompetenciaDto toDto(this Competencia entidad)
        {
            CompetenciaDto dto = new CompetenciaDto();

            dto.CompetenciaId = entidad.CompetenciaId;
            dto.AreaCurricularId = entidad.AreaCurricularId;
            dto.Nombre = entidad.Nombre;
            dto.Descripcion = entidad.Descripcion;
            dto.EsTransversal = entidad.EsTransversal;

            return dto;
        }

        public static Competencia toEntidadEnModificacion(this CompetenciaDto dto, Competencia entidad)
        {
            entidad.AreaCurricularId = dto.AreaCurricularId;
            entidad.Nombre = dto.Nombre;
            entidad.Descripcion = dto.Descripcion;
            entidad.EsTransversal = dto.EsTransversal;

            return entidad;
        }

        public static Competencia toEntidad(this CompetenciaDto dto)
        {
            var entidad = new Competencia();

            entidad.AreaCurricularId = dto.AreaCurricularId;
            entidad.Nombre = dto.Nombre;
            entidad.Descripcion = dto.Descripcion;
            entidad.EsTransversal = dto.EsTransversal;

            return entidad;
        }
    }
}
