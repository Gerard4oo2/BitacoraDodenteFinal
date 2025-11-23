using BitacoraDocente.Intercambio.Dto;
using BitacoraDocente.Intercambio.Dto.General;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BitacoraDocente.Dominio.Servicios
{
    public interface ISesionServicio
    {
        Task<ResultadoOperacion<SesionDto>> AgregarAsync(SesionDto dto);
        Task<ResultadoOperacion<SesionDto>> ModificarAsync(int id, SesionDto dto);
        Task<ResultadoOperacion<bool>> EliminarAsync(int id);
        Task<ResultadoOperacion<List<SesionDto>>> ListarAsync();
        Task<ResultadoOperacion<SesionDto>> ObtenerAsync(int id);
    }
}