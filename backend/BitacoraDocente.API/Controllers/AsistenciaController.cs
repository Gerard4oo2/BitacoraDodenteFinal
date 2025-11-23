using BitacoraDocente.Dominio.Servicios;
using BitacoraDocente.Intercambio.Dto;
using BitacoraDocente.Intercambio.Dto.General;
using Microsoft.AspNetCore.Mvc;

namespace BitacoraDocente.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AsistenciaController : ControllerBase
    {
        private readonly IAsistenciaServicio _asistenciaServicio;

        public AsistenciaController(IAsistenciaServicio asistenciaServicio)
        {
            _asistenciaServicio = asistenciaServicio;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ResultadoOperacion<AsistenciaDto>>> Obtener(int id)
        {
            try
            {
                var respuesta = await _asistenciaServicio.ObtenerAsync(id);
                return Ok(respuesta);
            }
            catch (Exception ex)
            {
                return Ok(ResultadoOperacion<AsistenciaDto>.SetError(ex.Message));
            }
        }

        [HttpGet("listar")]
        public async Task<ActionResult<ResultadoOperacion<List<AsistenciaDto>>>> Listar()
        {
            try
            {
                var respuesta = await _asistenciaServicio.ListarAsync();
                return Ok(respuesta);
            }
            catch (Exception ex)
            {
                return Ok(ResultadoOperacion<List<AsistenciaDto>>.SetError(ex.Message));
            }
        }

        [HttpPost]
        public async Task<ActionResult<ResultadoOperacion<AsistenciaDto>>> Agregar([FromBody] AsistenciaDto dto)
        {
            try
            {
                var respuesta = await _asistenciaServicio.AgregarAsync(dto);
                return Ok(respuesta);
            }
            catch (Exception ex)
            {
                return Ok(ResultadoOperacion<AsistenciaDto>.SetError(ex.Message));
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ResultadoOperacion<AsistenciaDto>>> Modificar(int id, [FromBody] AsistenciaDto dto)
        {
            try
            {
                var respuesta = await _asistenciaServicio.ModificarAsync(id, dto);
                return Ok(respuesta);
            }
            catch (Exception ex)
            {
                return Ok(ResultadoOperacion<AsistenciaDto>.SetError(ex.Message));
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<ResultadoOperacion<bool>>> Eliminar(int id)
        {
            try
            {
                var respuesta = await _asistenciaServicio.EliminarAsync(id);
                return Ok(respuesta);
            }
            catch (Exception ex)
            {
                return Ok(ResultadoOperacion<bool>.SetError(ex.Message));
            }
        }
    }
}