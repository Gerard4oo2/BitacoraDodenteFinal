using BitacoraDocente.Dominio.Servicios;
using BitacoraDocente.Intercambio.Dto;
using BitacoraDocente.Intercambio.Dto.General;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BitacoraDocente.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CompetenciaController : ControllerBase
    {
        private readonly ICompetenciaServicio _competenciaServicio;

        public CompetenciaController(ICompetenciaServicio competenciaServicio)
        {
            _competenciaServicio = competenciaServicio;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ResultadoOperacion<CompetenciaDto>>> Obtener(int id)
        {
            try
            {
                var respuesta = await _competenciaServicio.ObtenerAsync(id);
                return Ok(respuesta);
            }
            catch (Exception ex)
            {
                return Ok(ResultadoOperacion<CompetenciaDto>.SetError(ex.Message));
            }
        }

        [HttpGet("listar")]
        public async Task<ActionResult<ResultadoOperacion<List<CompetenciaDto>>>> Listar()
        {
            try
            {
                var respuesta = await _competenciaServicio.ListarAsync();
                return Ok(respuesta);
            }
            catch (Exception ex)
            {
                return Ok(ResultadoOperacion<List<CompetenciaDto>>.SetError(ex.Message));
            }
        }

        [HttpPost]
        public async Task<ActionResult<ResultadoOperacion<CompetenciaDto>>> Agregar([FromBody] CompetenciaDto dto)
        {
            try
            {
                var respuesta = await _competenciaServicio.AgregarAsync(dto);
                return Ok(respuesta);
            }
            catch (Exception ex)
            {
                return Ok(ResultadoOperacion<CompetenciaDto>.SetError(ex.Message));
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ResultadoOperacion<CompetenciaDto>>> Modificar(int id, [FromBody] CompetenciaDto dto)
        {
            try
            {
                var respuesta = await _competenciaServicio.ModificarAsync(id, dto);
                return Ok(respuesta);
            }
            catch (Exception ex)
            {
                return Ok(ResultadoOperacion<CompetenciaDto>.SetError(ex.Message));
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<ResultadoOperacion<bool>>> Eliminar(int id)
        {
            try
            {
                var respuesta = await _competenciaServicio.EliminarAsync(id);
                return Ok(respuesta);
            }
            catch (Exception ex)
            {
                return Ok(ResultadoOperacion<bool>.SetError(ex.Message));
            }
        }
    }
}