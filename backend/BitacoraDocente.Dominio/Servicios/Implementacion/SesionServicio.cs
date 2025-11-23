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
    public class SesionServicio : ISesionServicio
    {
        private readonly AppDbContext _context;

        public SesionServicio(AppDbContext context)
        {
            _context = context;
        }

        public async Task<ResultadoOperacion<SesionDto>> AgregarAsync(SesionDto dto)
        {
            try
            {
                if (dto == null)
                    return ResultadoOperacion<SesionDto>.SetError("El dto es nulo.");

                var entidad = dto.toEntidad();

                var validacion = entidad.Validar();
                if (!validacion.Exito)
                    return ResultadoOperacion<SesionDto>.SetError(validacion.Mensaje);

                // Validar si existe la unidad
                var unidadExiste = await _context.UnidadesDidacticas.AnyAsync(u => u.UnidadDidacticaId == dto.UnidadDidacticaId);
                if (!unidadExiste)
                    return ResultadoOperacion<SesionDto>.SetError("La unidad didáctica no existe.");

                await _context.Sesiones.AddAsync(entidad);
                await _context.SaveChangesAsync();

                dto = entidad.toDto();
                return ResultadoOperacion<SesionDto>.SetExito(dto);
            }
            catch (Exception ex)
            {
                return ResultadoOperacion<SesionDto>.SetError(ex.Message);
            }
        }

        public async Task<ResultadoOperacion<bool>> EliminarAsync(int id)
        {
            try
            {
                var entidad = await _context.Sesiones.FindAsync(id);

                if (entidad == null)
                    return ResultadoOperacion<bool>.SetError($"No se encontró la sesión con ID {id}");

                bool tieneRelacionados = await _context.Desempenios.AnyAsync(d => d.SesionId == id) ||
                                             await _context.Asistencias.AnyAsync(a => a.SesionId == id);

                if (tieneRelacionados)
                {
                    return ResultadoOperacion<bool>.SetError("Esta sesión tiene elementos relacionados. No se puede eliminar.");
                }

                _context.Sesiones.Remove(entidad);
                await _context.SaveChangesAsync();

                return ResultadoOperacion<bool>.SetExito(true);
            }
            catch (Exception ex)
            {
                return ResultadoOperacion<bool>.SetError(ex.Message);
            }
        }

        public async Task<ResultadoOperacion<List<SesionDto>>> ListarAsync()
        {
            try
            {
                var lista = await _context.Sesiones.ToListAsync();
                var listaDto = lista.Select(x => x.toDto()).ToList();

                return ResultadoOperacion<List<SesionDto>>.SetExito(listaDto);
            }
            catch (Exception ex)
            {
                return ResultadoOperacion<List<SesionDto>>.SetError(ex.Message);
            }
        }

        public async Task<ResultadoOperacion<SesionDto>> ModificarAsync(int id, SesionDto dto)
        {
            try
            {
                var entidad = await _context.Sesiones.FindAsync(id);

                if (entidad == null)
                    return ResultadoOperacion<SesionDto>.SetError($"No se encontró la sesión con ID {id}");

                entidad = dto.toEntidadEnModificacion(entidad);

                var validacion = entidad.Validar();
                if (!validacion.Exito)
                    return ResultadoOperacion<SesionDto>.SetError(validacion.Mensaje);

                // Validar Unidad
                var unidadExiste = await _context.UnidadesDidacticas.AnyAsync(x => x.UnidadDidacticaId == entidad.UnidadDidacticaId);
                if (!unidadExiste)
                    return ResultadoOperacion<SesionDto>.SetError("La unidad didáctica no existe.");

                _context.Sesiones.Update(entidad);
                await _context.SaveChangesAsync();

                return ResultadoOperacion<SesionDto>.SetExito(entidad.toDto());
            }
            catch (Exception ex)
            {
                return ResultadoOperacion<SesionDto>.SetError(ex.Message);
            }
        }

        public async Task<ResultadoOperacion<SesionDto>> ObtenerAsync(int id)
        {
            try
            {
                var entidad = await _context.Sesiones.FindAsync(id);

                if (entidad == null)
                    return ResultadoOperacion<SesionDto>.SetError($"Sesión con ID {id} no encontrada.");

                return ResultadoOperacion<SesionDto>.SetExito(entidad.toDto());
            }
            catch (Exception ex)
            {
                return ResultadoOperacion<SesionDto>.SetError(ex.Message);
            }
        }
    }
}