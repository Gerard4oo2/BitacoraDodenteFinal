using BitacoraDocente.Intercambio.Dto;
using BitacoraDocente.Intercambio.Dto.General;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BitacoraDocente.Dominio.Servicios
{
    public interface IObservacionServicio
    {
        Task<ResultadoOperacion<ObservacionDto>> ObtenerAsync(int id);
        Task<ResultadoOperacion<List<ObservacionDto>>> ListarAsync();
        Task<ResultadoOperacion<ObservacionDto>> AgregarAsync(ObservacionDto dto);
        Task<ResultadoOperacion<ObservacionDto>> ModificarAsync(int id, ObservacionDto dto);
        Task<ResultadoOperacion<bool>> EliminarAsync(int id);
    }
}
