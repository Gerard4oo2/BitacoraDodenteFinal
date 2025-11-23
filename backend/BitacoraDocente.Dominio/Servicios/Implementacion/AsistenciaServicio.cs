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
    public class AsistenciaServicio : IAsistenciaServicio
    {
        private readonly AppDbContext _context;

        public AsistenciaServicio(AppDbContext context)
        {
            _context = context;
        }

        public async Task<ResultadoOperacion<AsistenciaDto>> AgregarAsync(AsistenciaDto dto)
        {
            try
            {
                if (dto == null)
                {
                    return ResultadoOperacion<AsistenciaDto>.SetError("El dto es nulo.");
                }

                var entidad = dto.toEntidad();

                // Validación de la entidad
                var validacion = entidad.Validar();
                if (!validacion.Exito)
                {
                    return ResultadoOperacion<AsistenciaDto>.SetError(validacion.Mensaje);
                }

                // Evitar duplicados (mismo estudiante, sesión y fecha)
                var existe = await _context.Asistencias
                    .Where(a => a.EstudianteId == entidad.EstudianteId
                             && a.SesionId == entidad.SesionId)
                    .ToListAsync();

                if (existe.Any())
                {
                    return ResultadoOperacion<AsistenciaDto>.SetError("La asistencia para este estudiante y sesión ya existe.");
                }
                





                await _context.Asistencias.AddAsync(entidad);
                await _context.SaveChangesAsync();

                dto = entidad.toDto();
                return ResultadoOperacion<AsistenciaDto>.SetExito(dto);
            }
            catch (Exception ex)
            {
                return ResultadoOperacion<AsistenciaDto>.SetError(ex.Message);
            }
        }

        public async Task<ResultadoOperacion<bool>> EliminarAsync(int id)
        {
            try
            {
                var entidad = await _context.Asistencias.FindAsync(id);

                if (entidad == null)
                {
                    return ResultadoOperacion<bool>.SetError($"No se encontró la asistencia con {id}");
                }

                // Si tuvieses reglas para relaciones, verificarlas aquí.
                _context.Asistencias.Remove(entidad);
                await _context.SaveChangesAsync();

                return ResultadoOperacion<bool>.SetExito(true);
            }
            catch (Exception ex)
            {
                return ResultadoOperacion<bool>.SetError(ex.Message);
            }
        }

        public async Task<ResultadoOperacion<List<AsistenciaDto>>> ListarAsync()
        {
            try
            {
                var lista = await _context.Asistencias.ToListAsync();
                var listaDto = lista.Select(x => x.toDto()).ToList();
                return ResultadoOperacion<List<AsistenciaDto>>.SetExito(listaDto);
            }
            catch (Exception ex)
            {
                return ResultadoOperacion<List<AsistenciaDto>>.SetError(ex.Message);
            }
        }

        public async Task<ResultadoOperacion<AsistenciaDto>> ModificarAsync(int id, AsistenciaDto dto)
        {
            try
            {
                var entidad = await _context.Asistencias.FindAsync(id);

                if (entidad == null)
                {
                    return ResultadoOperacion<AsistenciaDto>.SetError($"No se encontró la asistencia con {id}");
                }

                entidad = dto.toEntidadEnModificacion(entidad);

                var validacion = entidad.Validar();
                if (!validacion.Exito)
                {
                    return ResultadoOperacion<AsistenciaDto>.SetError(validacion.Mensaje);
                }

                // Evitar duplicados al modificar
                var existe = await _context.Asistencias
                    .Where(a => a.EstudianteId == entidad.EstudianteId
                             && a.SesionId == entidad.SesionId
                             && a.AsistenciaId != id)
                    .ToListAsync();

                if (existe.Any())
                {
                    return ResultadoOperacion<AsistenciaDto>.SetError("Otra asistencia con el mismo estudiante y sesión ya existe.");
                }







                _context.Asistencias.Update(entidad);
                await _context.SaveChangesAsync();

                return ResultadoOperacion<AsistenciaDto>.SetExito(entidad.toDto());
            }
            catch (Exception ex)
            {
                return ResultadoOperacion<AsistenciaDto>.SetError(ex.Message);
            }
        }

        public async Task<ResultadoOperacion<AsistenciaDto>> ObtenerAsync(int id)
        {
            try
            {
                var entidad = await _context.Asistencias.FindAsync(id);
                if (entidad == null)
                {
                    return ResultadoOperacion<AsistenciaDto>.SetError($"Asistencia con ID {id} no encontrado.");
                }

                var dto = entidad.toDto();
                return ResultadoOperacion<AsistenciaDto>.SetExito(dto);
            }
            catch (Exception ex)
            {
                return ResultadoOperacion<AsistenciaDto>.SetError(ex.Message);
            }
        }
    }
}