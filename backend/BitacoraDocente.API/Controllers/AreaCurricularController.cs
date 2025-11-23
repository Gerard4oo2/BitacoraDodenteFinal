using BitacoraDocente.Dominio.Servicios;
using BitacoraDocente.Dominio.Servicios.Implementacion;
using BitacoraDocente.Intercambio.Dto;
using BitacoraDocente.Intercambio.Dto.General;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BitacoraDocente.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AreaCurricularController : ControllerBase
    {
        private readonly IAreaCurricularServicio _areaCurricularServicio;

        public AreaCurricularController(IAreaCurricularServicio areaCurricularServicio)
        {
            this._areaCurricularServicio = areaCurricularServicio;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ResultadoOperacion<AreaCurricularDto>>> Obtener(int id)
        {
            try
            {
                var respuesta = await _areaCurricularServicio.ObtenerAsync(id);
                return Ok(respuesta);
            }
            catch (Exception ex)
            {
                return Ok(ResultadoOperacion<AreaCurricularDto>.SetError(ex.Message));
            }
        }

        [HttpGet("listar")]
        public async Task<ActionResult<ResultadoOperacion<List<AreaCurricularDto>>>> Listar()
        {
            try
            {
                var respuesta = await _areaCurricularServicio.ListarAsync();
                return Ok(respuesta);
            }
            catch (Exception ex)
            {
                return Ok(ResultadoOperacion<List<AreaCurricularDto>>.SetError(ex.Message));
            }
        }

        [HttpPost]
        public async Task<ActionResult<ResultadoOperacion<AreaCurricularDto>>> Agregar([FromBody] AreaCurricularDto dto)
        {
            try
            {
                var respuesta = await _areaCurricularServicio.AgregarAsync(dto);
                return Ok(respuesta);
            }
            catch (Exception ex)
            {
                return Ok(ResultadoOperacion<AreaCurricularDto>.SetError(ex.Message));
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ResultadoOperacion<AreaCurricularDto>>> Modificar(int id, [FromBody] AreaCurricularDto dto)
        {
            try
            {
                var respuesta = await _areaCurricularServicio.ModificarAsync(id, dto);
                return Ok(respuesta);
            }
            catch (Exception ex)
            {
                return Ok(ResultadoOperacion<AreaCurricularDto>.SetError(ex.Message));
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<ResultadoOperacion<bool>>> Eliminar(int id)
        {
            try
            {
                var respuesta = await _areaCurricularServicio.EliminarAsync(id);
                return Ok(respuesta);
            }
            catch (Exception ex)
            {
                return Ok(ResultadoOperacion<bool>.SetError(ex.Message));
            }
        }
    }
}
