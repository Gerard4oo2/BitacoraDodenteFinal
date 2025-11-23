using BitacoraDocente.Intercambio.Dto;
using BitacoraDocente.Intercambio.Dto.General;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BitacoraDocente.Dominio.Servicios
{
    public interface IAsistenciaServicio
    {
        Task<ResultadoOperacion<AsistenciaDto>> ObtenerAsync(int id);
        Task<ResultadoOperacion<List<AsistenciaDto>>> ListarAsync();
        Task<ResultadoOperacion<AsistenciaDto>> AgregarAsync(AsistenciaDto dto);
        Task<ResultadoOperacion<AsistenciaDto>> ModificarAsync(int id, AsistenciaDto dto);
        Task<ResultadoOperacion<bool>> EliminarAsync(int id);
    }
}