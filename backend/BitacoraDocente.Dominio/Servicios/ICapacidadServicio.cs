using BitacoraDocente.Intercambio.Dto;
using BitacoraDocente.Intercambio.Dto.General;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BitacoraDocente.Dominio.Servicios
{
    public interface ICapacidadServicio
    {
        Task<ResultadoOperacion<CapacidadDto>> ObtenerAsync(int id);
        Task<ResultadoOperacion<List<CapacidadDto>>> ListarAsync();
        Task<ResultadoOperacion<CapacidadDto>> AgregarAsync(CapacidadDto dto);
        Task<ResultadoOperacion<CapacidadDto>> ModificarAsync(int id, CapacidadDto dto);
        Task<ResultadoOperacion<bool>> EliminarAsync(int id);
    }
}
