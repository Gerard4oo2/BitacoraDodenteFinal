using BitacoraDocente.Dominio.Servicios;
using BitacoraDocente.Intercambio.Dto;
using BitacoraDocente.Intercambio.Dto.General;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BitacoraDocente.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PlanificacionController : ControllerBase
    {
        private readonly IPlanificacionServicio _planificacionServicio;

        public PlanificacionController(IPlanificacionServicio planificacionServicio)
        {
            this._planificacionServicio = planificacionServicio;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ResultadoOperacion<PlanificacionDto>>> Obtener(int id)
        {
            try
            {
                var respuesta = await _planificacionServicio.ObtenerAsync(id);
                return Ok(respuesta);
            }
            catch (Exception ex)
            {
                return Ok(ResultadoOperacion<PlanificacionDto>.SetError(ex.Message));
            }
        }

        [HttpGet("listar")]
        public async Task<ActionResult<ResultadoOperacion<List<PlanificacionDto>>>> Listar()
        {
            try
            {
                var respuesta = await _planificacionServicio.ListarAsync();
                return Ok(respuesta);
            }
            catch (Exception ex)
            {
                return Ok(ResultadoOperacion<List<PlanificacionDto>>.SetError(ex.Message));
            }
        }

        [HttpPost]
        public async Task<ActionResult<ResultadoOperacion<PlanificacionDto>>> Agregar([FromBody] PlanificacionDto dto)
        {
            try
            {
                var respuesta = await _planificacionServicio.AgregarAsync(dto);
                return Ok(respuesta);
            }
            catch (Exception ex)
            {
                return Ok(ResultadoOperacion<PlanificacionDto>.SetError(ex.Message));
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ResultadoOperacion<PlanificacionDto>>> Modificar(int id, [FromBody] PlanificacionDto dto)
        {
            try
            {
                var respuesta = await _planificacionServicio.ModificarAsync(id, dto);
                return Ok(respuesta);
            }
            catch (Exception ex)
            {
                return Ok(ResultadoOperacion<PlanificacionDto>.SetError(ex.Message));
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<ResultadoOperacion<bool>>> Eliminar(int id)
        {
            try
            {
                var respuesta = await _planificacionServicio.EliminarAsync(id);
                return Ok(respuesta);
            }
            catch (Exception ex)
            {
                return Ok(ResultadoOperacion<bool>.SetError(ex.Message));
            }
        }
    }
}
