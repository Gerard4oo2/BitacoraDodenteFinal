using BitacoraDocente.Intercambio.Dto;
using BitacoraDocente.Intercambio.Dto.General;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BitacoraDocente.Dominio.Servicios
{
    public interface ICompetenciaServicio
    {
        Task<ResultadoOperacion<CompetenciaDto>> ObtenerAsync(int id);
        Task<ResultadoOperacion<List<CompetenciaDto>>> ListarAsync();
        Task<ResultadoOperacion<CompetenciaDto>> AgregarAsync(CompetenciaDto dto);
        Task<ResultadoOperacion<CompetenciaDto>> ModificarAsync(int id, CompetenciaDto dto);
        Task<ResultadoOperacion<bool>> EliminarAsync(int id);
    }
}
