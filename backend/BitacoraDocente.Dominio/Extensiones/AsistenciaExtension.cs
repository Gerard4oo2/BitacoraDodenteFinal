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
    public static class AsistenciaExtension
    {
        public static AsistenciaDto toDto(this Asistencia entidad)
        {
            AsistenciaDto dto = new AsistenciaDto();

            dto.AsistenciaId = entidad.AsistenciaId;
            dto.EstudianteId = entidad.EstudianteId;
            dto.SesionId = entidad.SesionId;

            dto.Estado = new GeneralDto()
            {
                Id = (int)entidad.Estado,
                Nombre = entidad.Estado.ToString()
            };

            return dto;
        }

        public static Asistencia toEntidad(this AsistenciaDto dto)
        {
            var entidad = new Asistencia();

            entidad.EstudianteId = dto.EstudianteId;
            entidad.SesionId = dto.SesionId;
            entidad.Estado = (Comun.Enumeracion.TipoAsistencia)dto.Estado!.Id;


            return entidad;
        }

        public static Asistencia toEntidadEnModificacion(this AsistenciaDto dto, Asistencia entidad)
        {
            entidad.EstudianteId = dto.EstudianteId;
            entidad.SesionId = dto.SesionId;
            entidad.Estado = (Comun.Enumeracion.TipoAsistencia)dto.Estado!.Id;

            return entidad;
        }
    }
}