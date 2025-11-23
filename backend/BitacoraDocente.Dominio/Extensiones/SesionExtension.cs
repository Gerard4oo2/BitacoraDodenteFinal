using BitacoraDocente.Dominio.Modelo;
using BitacoraDocente.Intercambio.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BitacoraDocente.Dominio.Extensiones
{
    public static class SesionExtension
    {
        public static SesionDto toDto(this Sesion entidad)
        {
            SesionDto dto = new SesionDto();

            dto.SesionId = entidad.SesionId;
            dto.UnidadDidacticaId = entidad.UnidadDidacticaId;
            dto.CompetenciaId = entidad.CompetenciaId;
            dto.Titulo = entidad.Titulo;
            dto.Fecha = entidad.Fecha;
            dto.Proposito = entidad.Proposito;

            return dto;
        }

        public static Sesion toEntidadEnModificacion(
            this SesionDto dto,
            Sesion entidad)
        {
            entidad.UnidadDidacticaId = dto.UnidadDidacticaId;
            entidad.CompetenciaId = dto.CompetenciaId;
            entidad.Titulo = dto.Titulo;
            entidad.Fecha = dto.Fecha;
            entidad.Proposito = dto.Proposito;

            return entidad;
        }

        public static Sesion toEntidad(this SesionDto dto)
        {
            var entidad = new Sesion();

            entidad.UnidadDidacticaId = dto.UnidadDidacticaId;
            entidad.CompetenciaId = dto.CompetenciaId;
            entidad.Titulo = dto.Titulo;
            entidad.Fecha = dto.Fecha;
            entidad.Proposito = dto.Proposito;

            return entidad;
        }
    }
}