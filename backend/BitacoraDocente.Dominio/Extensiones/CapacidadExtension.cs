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
    public static class CapacidadExtension
    {
        public static CapacidadDto toDto(this Capacidad entidad)
        {
            CapacidadDto dto = new CapacidadDto();

            dto.CapacidadId = entidad.CapacidadId;
            dto.CompetenciaId = entidad.CompetenciaId;
            dto.Nombre = entidad.Nombre;
            dto.Descripcion = entidad.Descripcion;

            return dto;
        }

        public static Capacidad toEntidadEnModificacion(this CapacidadDto dto, Capacidad entidad)
        {
            entidad.CompetenciaId = dto.CompetenciaId;
            entidad.Nombre = dto.Nombre;
            entidad.Descripcion = dto.Descripcion;

            return entidad;
        }

        public static Capacidad toEntidad(this CapacidadDto dto)
        {
            var entidad = new Capacidad();

            entidad.CompetenciaId = dto.CompetenciaId;
            entidad.Nombre = dto.Nombre;
            entidad.Descripcion = dto.Descripcion;

            return entidad;
        }
    }
}