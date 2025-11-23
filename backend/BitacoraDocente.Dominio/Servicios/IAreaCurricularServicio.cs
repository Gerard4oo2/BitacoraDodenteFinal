using BitacoraDocente.Intercambio.Dto;
using BitacoraDocente.Intercambio.Dto.General;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BitacoraDocente.Dominio.Servicios
{
    public interface IAreaCurricularServicio
    {
        Task<ResultadoOperacion<AreaCurricularDto>> ObtenerAsync(int id);
        Task<ResultadoOperacion<List<AreaCurricularDto>>> ListarAsync();
        Task<ResultadoOperacion<AreaCurricularDto>> AgregarAsync(AreaCurricularDto dto);
        Task<ResultadoOperacion<AreaCurricularDto>> ModificarAsync(int id, AreaCurricularDto dto);
        Task<ResultadoOperacion<bool>> EliminarAsync(int id);
    }
}
