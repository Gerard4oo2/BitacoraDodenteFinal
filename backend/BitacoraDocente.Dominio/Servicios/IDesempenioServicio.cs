using BitacoraDocente.Intercambio.Dto;
using BitacoraDocente.Intercambio.Dto.General;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BitacoraDocente.Dominio.Servicios
{
    public interface IDesempenioServicio
    {
        Task<ResultadoOperacion<DesempenioDto>> ObtenerAsync(int id);
        Task<ResultadoOperacion<List<DesempenioDto>>> ListarAsync();
        Task<ResultadoOperacion<DesempenioDto>> AgregarAsync(DesempenioDto dto);
        Task<ResultadoOperacion<DesempenioDto>> ModificarAsync(int id, DesempenioDto dto);
        Task<ResultadoOperacion<bool>> EliminarAsync(int id);
    }
}