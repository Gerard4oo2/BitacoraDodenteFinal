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
    public static class DesempenioExtension
    {
        public static DesempenioDto toDto(this Desempenio entidad)
        {
            var dto = new DesempenioDto();

            dto.DesempenioId = entidad.DesempenioId;
            dto.CapacidadId = entidad.CapacidadId;
            dto.EstudianteId = entidad.EstudianteId;
            dto.SesionId = entidad.SesionId;
            dto.EstaLogrado = entidad.EstaLogrado;

            return dto;
        }

        public static Desempenio toEntidad(this DesempenioDto dto)
        {
            var entidad = new Desempenio();

            entidad.CapacidadId = dto.CapacidadId;
            entidad.EstudianteId = dto.EstudianteId;
            entidad.SesionId = dto.SesionId;
            entidad.EstaLogrado = dto.EstaLogrado;

            return entidad;
        }

        public static Desempenio toEntidadEnModificacion(this DesempenioDto dto, Desempenio entidad)
        {
            entidad.CapacidadId = dto.CapacidadId;
            entidad.EstudianteId = dto.EstudianteId;
            entidad.SesionId = dto.SesionId;
            entidad.EstaLogrado = dto.EstaLogrado;

            return entidad;
        }
    }
}