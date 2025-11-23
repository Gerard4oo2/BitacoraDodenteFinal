using BitacoraDocente.Dominio.Extensiones;
using BitacoraDocente.Intercambio.Dto;
using BitacoraDocente.Intercambio.Dto.General;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BitacoraDocente.Dominio.Servicios.Implementacion
{
    public class UnidadDidacticaServicio : IUnidadDidacticaServicio
    {
        private readonly AppDbContext _context;

        public UnidadDidacticaServicio(AppDbContext context)
        {
            _context = context;
        }

        public async Task<ResultadoOperacion<UnidadDidacticaDto>> AgregarAsync(UnidadDidacticaDto dto)
        {
            try
            {
                if (dto == null)
                    return ResultadoOperacion<UnidadDidacticaDto>.SetError("El dto es nulo.");

                var entidad = dto.toEntidad();

                var validacion = entidad.Validar();
                if (!validacion.Exito)
                    return ResultadoOperacion<UnidadDidacticaDto>.SetError(validacion.Mensaje);

                await _context.UnidadesDidacticas.AddAsync(entidad);
                await _context.SaveChangesAsync();

                dto = entidad.toDto();
                return ResultadoOperacion<UnidadDidacticaDto>.SetExito(dto);
            }
            catch (Exception ex)
            {
                return ResultadoOperacion<UnidadDidacticaDto>.SetError(ex.Message);
            }
        }

        public async Task<ResultadoOperacion<bool>> EliminarAsync(int id)
        {
            try
            {
                var entidad = await _context.UnidadesDidacticas.FindAsync(id);

                if (entidad == null)
                    return ResultadoOperacion<bool>.SetError($"No se encontró la Unidad Didáctica con ID {id}");

                // Validación de hijos (sesiones)
                bool tieneRelacionados = await _context.Sesiones.AnyAsync(s => s.UnidadDidacticaId == id);

                if (tieneRelacionados)
                    return ResultadoOperacion<bool>.SetError("La unidad tiene sesiones relacionadas. No se puede eliminar.");

                _context.UnidadesDidacticas.Remove(entidad);
                await _context.SaveChangesAsync();

                return ResultadoOperacion<bool>.SetExito(true);
            }
            catch (Exception ex)
            {
                return ResultadoOperacion<bool>.SetError(ex.Message);
            }
        }

        public async Task<ResultadoOperacion<List<UnidadDidacticaDto>>> ListarAsync(int planificacionId)
        {
            try
            {
                var lista = await _context.UnidadesDidacticas
                    .Where(u => u.PlanificacionId == planificacionId).ToListAsync();
                var listaDto = lista.Select(x => x.toDto()).ToList();

                return ResultadoOperacion<List<UnidadDidacticaDto>>.SetExito(listaDto);
            }
            catch (Exception ex)
            {
                return ResultadoOperacion<List<UnidadDidacticaDto>>.SetError(ex.Message);
            }
        }

        public async Task<ResultadoOperacion<UnidadDidacticaDto>> ModificarAsync(int id, UnidadDidacticaDto dto)
        {
            try
            {
                var entidad = await _context.UnidadesDidacticas.FindAsync(id);

                if (entidad == null)
                    return ResultadoOperacion<UnidadDidacticaDto>.SetError($"No se encontró la Unidad Didáctica con ID {id}");

                entidad = dto.toEntidadEnModificacion(entidad);

                var validacion = entidad.Validar();
                if (!validacion.Exito)
                    return ResultadoOperacion<UnidadDidacticaDto>.SetError(validacion.Mensaje);

                _context.UnidadesDidacticas.Update(entidad);
                await _context.SaveChangesAsync();

                return ResultadoOperacion<UnidadDidacticaDto>.SetExito(entidad.toDto());
            }
            catch (Exception ex)
            {
                return ResultadoOperacion<UnidadDidacticaDto>.SetError(ex.Message);
            }
        }

        public async Task<ResultadoOperacion<UnidadDidacticaDto>> ObtenerAsync(int id)
        {
            try
            {
                var entidad = await _context.UnidadesDidacticas.FindAsync(id);

                if (entidad == null)
                    return ResultadoOperacion<UnidadDidacticaDto>.SetError($"No se encontró la Unidad Didáctica con ID {id}");

                return ResultadoOperacion<UnidadDidacticaDto>.SetExito(entidad.toDto());
            }
            catch (Exception ex)
            {
                return ResultadoOperacion<UnidadDidacticaDto>.SetError(ex.Message);
            }
        }
    }
}