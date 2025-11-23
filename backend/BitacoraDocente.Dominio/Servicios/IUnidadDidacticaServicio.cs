using BitacoraDocente.Intercambio.Dto;
using BitacoraDocente.Intercambio.Dto.General;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BitacoraDocente.Dominio.Servicios
{
    public interface IUnidadDidacticaServicio
    {
        Task<ResultadoOperacion<UnidadDidacticaDto>> AgregarAsync(UnidadDidacticaDto dto);
        Task<ResultadoOperacion<UnidadDidacticaDto>> ModificarAsync(int id, UnidadDidacticaDto dto);
        Task<ResultadoOperacion<bool>> EliminarAsync(int id);
        Task<ResultadoOperacion<List<UnidadDidacticaDto>>> ListarAsync(int anio);
        Task<ResultadoOperacion<UnidadDidacticaDto>> ObtenerAsync(int id);
    }
}