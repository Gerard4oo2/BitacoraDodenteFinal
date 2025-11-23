using BitacoraDocente.Dominio.Servicios;
using BitacoraDocente.Intercambio.Dto;
using BitacoraDocente.Intercambio.Dto.General;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BitacoraDocente.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ObservacionController : ControllerBase
    {
        // Inyectamos el servicio de Observaci�n
        private readonly IObservacionServicio _observacionServicio;

        public ObservacionController(IObservacionServicio observacionServicio)
        {
            this._observacionServicio = observacionServicio;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ResultadoOperacion<ObservacionDto>>> Obtener(int id)
        {
            try
            {
                var respuesta = await _observacionServicio.ObtenerAsync(id);
                return Ok(respuesta);
            }
            catch (Exception ex)
            {
                return Ok(ResultadoOperacion<ObservacionDto>.SetError(ex.Message));
            }
        }

        [HttpGet("listar")]
        public async Task<ActionResult<ResultadoOperacion<List<ObservacionDto>>>> Listar()
        {
            try
            {
                var respuesta = await _observacionServicio.ListarAsync();
                return Ok(respuesta);
            }
            catch (Exception ex)
            {
                return Ok(ResultadoOperacion<List<ObservacionDto>>.SetError(ex.Message));
            }
        }

        [HttpPost]
        public async Task<ActionResult<ResultadoOperacion<ObservacionDto>>> Agregar([FromBody] ObservacionDto dto)
        {
            try
            {
                var respuesta = await _observacionServicio.AgregarAsync(dto);
                return Ok(respuesta);
            }
            catch (Exception ex)
            {
                return Ok(ResultadoOperacion<ObservacionDto>.SetError(ex.Message));
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ResultadoOperacion<ObservacionDto>>> Modificar(int id, [FromBody] ObservacionDto dto)
        {
            try
            {
                var respuesta = await _observacionServicio.ModificarAsync(id, dto);
                return Ok(respuesta);
            }
            catch (Exception ex)
            {
                return Ok(ResultadoOperacion<ObservacionDto>.SetError(ex.Message));
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<ResultadoOperacion<bool>>> Eliminar(int id)
        {
            try
            {
                var respuesta = await _observacionServicio.EliminarAsync(id);
                return Ok(respuesta);
            }
            catch (Exception ex)
            {
                return Ok(ResultadoOperacion<bool>.SetError(ex.Message));
            }
        }





    }
}