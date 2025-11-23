using BitacoraDocente.Dominio.Servicios;
using BitacoraDocente.Intercambio.Dto;
using BitacoraDocente.Intercambio.Dto.General;
using Microsoft.AspNetCore.Mvc;

namespace BitacoraDocente.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UnidadDidacticaController : ControllerBase
    {
        private readonly IUnidadDidacticaServicio _unidadServicio;

        public UnidadDidacticaController(IUnidadDidacticaServicio unidadServicio)
        {
            _unidadServicio = unidadServicio;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ResultadoOperacion<UnidadDidacticaDto>>> Obtener(int id)
        {
            try
            {
                var respuesta = await _unidadServicio.ObtenerAsync(id);
                return Ok(respuesta);
            }
            catch (Exception ex)
            {
                return Ok(ResultadoOperacion<UnidadDidacticaDto>.SetError(ex.Message));
            }
        }

        [HttpGet("listar/{planificacionId}")]
        public async Task<ActionResult<ResultadoOperacion<List<UnidadDidacticaDto>>>> Listar(int planificacionId)
        {
            try
            {
                var respuesta = await _unidadServicio.ListarAsync(planificacionId);
                return Ok(respuesta);
            }
            catch (Exception ex)
            {
                return Ok(ResultadoOperacion<List<UnidadDidacticaDto>>.SetError(ex.Message));
            }
        }

        [HttpPost]
        public async Task<ActionResult<ResultadoOperacion<UnidadDidacticaDto>>> Agregar([FromBody] UnidadDidacticaDto dto)
        {
            try
            {
                var respuesta = await _unidadServicio.AgregarAsync(dto);
                return Ok(respuesta);
            }
            catch (Exception ex)
            {
                return Ok(ResultadoOperacion<UnidadDidacticaDto>.SetError(ex.Message));
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ResultadoOperacion<UnidadDidacticaDto>>> Modificar(int id, [FromBody] UnidadDidacticaDto dto)
        {
            try
            {
                var respuesta = await _unidadServicio.ModificarAsync(id, dto);
                return Ok(respuesta);
            }
            catch (Exception ex)
            {
                return Ok(ResultadoOperacion<UnidadDidacticaDto>.SetError(ex.Message));
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<ResultadoOperacion<bool>>> Eliminar(int id)
        {
            try
            {
                var respuesta = await _unidadServicio.EliminarAsync(id);
                return Ok(respuesta);
            }
            catch (Exception ex)
            {
                return Ok(ResultadoOperacion<bool>.SetError(ex.Message));
            }
        }
    }
}