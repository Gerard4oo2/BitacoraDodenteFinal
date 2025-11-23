using BitacoraDocente.Intercambio.Dto;
using BitacoraDocente.Intercambio.Dto.General;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BitacoraDocente.Dominio.Servicios
{
    public interface IPlanificacionServicio
    {
        Task<ResultadoOperacion<PlanificacionDto>> ObtenerAsync(int id);
        Task<ResultadoOperacion<List<PlanificacionDto>>> ListarAsync();
        Task<ResultadoOperacion<PlanificacionDto>> AgregarAsync(PlanificacionDto dto);
        Task<ResultadoOperacion<PlanificacionDto>> ModificarAsync(int id, PlanificacionDto dto);
        Task<ResultadoOperacion<bool>> EliminarAsync(int id);
    }
}
