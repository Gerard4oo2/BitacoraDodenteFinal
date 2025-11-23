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
    public static class AreaCurricularExtension
    {
        public static AreaCurricularDto toDto(this AreaCurricular entidad)
        {
            AreaCurricularDto dto = new AreaCurricularDto();

            dto.AreaCurricularId = entidad.AreaCurricularId;
            dto.Nombre = entidad.Nombre;
            dto.Descripcion = entidad.Descripcion;

            return dto;
        }

        public static AreaCurricular toEntidad(this AreaCurricularDto dto)
        {
            var entidad = new AreaCurricular();

            entidad.Nombre = dto.Nombre;
            entidad.Descripcion = dto.Descripcion;

            return entidad;
        }

        public static AreaCurricular toEntidadEnModificacion(this AreaCurricularDto dto, AreaCurricular entidad)
        {
            entidad.Nombre = dto.Nombre;
            entidad.Descripcion = dto.Descripcion;

            return entidad;
        }
    }
}
