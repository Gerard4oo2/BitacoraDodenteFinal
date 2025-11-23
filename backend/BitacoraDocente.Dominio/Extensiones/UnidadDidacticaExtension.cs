using BitacoraDocente.Dominio.Modelo;
using BitacoraDocente.Intercambio.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace BitacoraDocente.Dominio.Extensiones
{
    public static class UnidadDidacticaExtension
    {
        public static UnidadDidacticaDto toDto(this UnidadDidactica entidad)
        {
            UnidadDidacticaDto dto = new UnidadDidacticaDto();

            dto.UnidadDidacticaId = entidad.UnidadDidacticaId;
            dto.PlanificacionId = entidad.PlanificacionId;
            dto.Titulo = entidad.Titulo;

            return dto;
        }

        public static UnidadDidactica toEntidadEnModificacion(this UnidadDidacticaDto dto, UnidadDidactica entidad)
        {
            entidad.PlanificacionId = dto.PlanificacionId;
            entidad.Titulo = dto.Titulo;

            return entidad;
        }

        public static UnidadDidactica toEntidad(this UnidadDidacticaDto dto)
        {
            var entidad = new UnidadDidactica();

            entidad.PlanificacionId = dto.PlanificacionId;
            entidad.Titulo = dto.Titulo;

            return entidad;
        }
    }
}