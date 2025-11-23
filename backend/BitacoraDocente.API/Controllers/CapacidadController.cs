using BitacoraDocente.Dominio.Servicios;
using BitacoraDocente.Intercambio.Dto;
using BitacoraDocente.Intercambio.Dto.General;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BitacoraDocente.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CapacidadController : ControllerBase
    {
        private readonly ICapacidadServicio _capacidadServicio;

        public CapacidadController(ICapacidadServicio capacidadServicio)
        {
            _capacidadServicio = capacidadServicio;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ResultadoOperacion<CapacidadDto>>> Obtener(int id)
        {
            try
            {
                var respuesta = await _capacidadServicio.ObtenerAsync(id);
                return Ok(respuesta);
            }
            catch (Exception ex)
            {
                return Ok(ResultadoOperacion<CapacidadDto>.SetError(ex.Message));
            }
        }

        [HttpGet("listar")]
        public async Task<ActionResult<ResultadoOperacion<List<CapacidadDto>>>> Listar()
        {
            try
            {
                var respuesta = await _capacidadServicio.ListarAsync();
                return Ok(respuesta);
            }
            catch (Exception ex)
            {
                return Ok(ResultadoOperacion<List<CapacidadDto>>.SetError(ex.Message));
            }
        }

        [HttpPost]
        public async Task<ActionResult<ResultadoOperacion<CapacidadDto>>> Agregar([FromBody] CapacidadDto dto)
        {
            try
            {
                var respuesta = await _capacidadServicio.AgregarAsync(dto);
                return Ok(respuesta);
            }
            catch (Exception ex)
            {
                return Ok(ResultadoOperacion<CapacidadDto>.SetError(ex.Message));
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ResultadoOperacion<CapacidadDto>>> Modificar(int id, [FromBody] CapacidadDto dto)
        {
            try
            {
                var respuesta = await _capacidadServicio.ModificarAsync(id, dto);
                return Ok(respuesta);
            }
            catch (Exception ex)
            {
                return Ok(ResultadoOperacion<CapacidadDto>.SetError(ex.Message));
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<ResultadoOperacion<bool>>> Eliminar(int id)
        {
            try
            {
                var respuesta = await _capacidadServicio.EliminarAsync(id);
                return Ok(respuesta);
            }
            catch (Exception ex)
            {
                return Ok(ResultadoOperacion<bool>.SetError(ex.Message));
            }
        }
    }
}