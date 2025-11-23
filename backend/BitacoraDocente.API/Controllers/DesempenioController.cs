using BitacoraDocente.Dominio.Servicios;
using BitacoraDocente.Intercambio.Dto;
using BitacoraDocente.Intercambio.Dto.General;
using Microsoft.AspNetCore.Mvc;

namespace BitacoraDocente.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DesempenioController : ControllerBase
    {
        private readonly IDesempenioServicio _desempenioServicio;

        public DesempenioController(IDesempenioServicio desempenioServicio)
        {
            _desempenioServicio = desempenioServicio;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ResultadoOperacion<DesempenioDto>>> Obtener(int id)
        {
            try
            {
                var respuesta = await _desempenioServicio.ObtenerAsync(id);
                return Ok(respuesta);
            }
            catch (Exception ex)
            {
                return Ok(ResultadoOperacion<DesempenioDto>.SetError(ex.Message));
            }
        }

        [HttpGet("listar")]
        public async Task<ActionResult<ResultadoOperacion<List<DesempenioDto>>>> Listar()
        {
            try
            {
                var respuesta = await _desempenioServicio.ListarAsync();
                return Ok(respuesta);
            }
            catch (Exception ex)
            {
                return Ok(ResultadoOperacion<List<DesempenioDto>>.SetError(ex.Message));
            }
        }

        [HttpPost]
        public async Task<ActionResult<ResultadoOperacion<DesempenioDto>>> Agregar([FromBody] DesempenioDto dto)
        {
            try
            {
                var respuesta = await _desempenioServicio.AgregarAsync(dto);
                return Ok(respuesta);
            }
            catch (Exception ex)
            {
                return Ok(ResultadoOperacion<DesempenioDto>.SetError(ex.Message));
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ResultadoOperacion<DesempenioDto>>> Modificar(int id, [FromBody] DesempenioDto dto)
        {
            try
            {
                var respuesta = await _desempenioServicio.ModificarAsync(id, dto);
                return Ok(respuesta);
            }
            catch (Exception ex)
            {
                return Ok(ResultadoOperacion<DesempenioDto>.SetError(ex.Message));
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<ResultadoOperacion<bool>>> Eliminar(int id)
        {
            try
            {
                var respuesta = await _desempenioServicio.EliminarAsync(id);
                return Ok(respuesta);
            }
            catch (Exception ex)
            {
                return Ok(ResultadoOperacion<bool>.SetError(ex.Message));
            }
        }
    }
}