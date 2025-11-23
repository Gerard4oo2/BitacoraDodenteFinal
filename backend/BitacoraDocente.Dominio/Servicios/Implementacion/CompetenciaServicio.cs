using BitacoraDocente.Dominio.Extensiones;
using BitacoraDocente.Dominio.Modelo;
using BitacoraDocente.Intercambio.Dto;
using BitacoraDocente.Intercambio.Dto.General;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BitacoraDocente.Dominio.Servicios.Implementacion
{
    public class CompetenciaServicio : ICompetenciaServicio
    {
        private readonly AppDbContext _context;

        public CompetenciaServicio(AppDbContext context)
        {
            _context = context;
        }

        public async Task<ResultadoOperacion<CompetenciaDto>> AgregarAsync(CompetenciaDto dto)
        {
            try
            {
                if (dto == null)
                {
                    return ResultadoOperacion<CompetenciaDto>.SetError("El dto es nulo.");
                }

                var entidad = dto.toEntidad();

                // Validaci�n
                var validacion = entidad.Validar();
                if (!validacion.Exito)
                {
                    return ResultadoOperacion<CompetenciaDto>.SetError(validacion.Mensaje);
                }

                // Validar duplicado: mismo nombre en el mismo �rea curricular
                var existe = await _context.Competencias
                    .Where(c => c.Nombre == entidad.Nombre && c.AreaCurricularId == entidad.AreaCurricularId)
                    .ToListAsync();

                if (existe.Any())
                {
                    return ResultadoOperacion<CompetenciaDto>.SetError("Ya existe una competencia con ese nombre en el área curricular seleccionada.");
                }

                // Guardar entidad
                await _context.Competencias.AddAsync(entidad);
                await _context.SaveChangesAsync();

                // Convertir a dto
                dto = entidad.toDto();

                return ResultadoOperacion<CompetenciaDto>.SetExito(dto);

            }
            catch (Exception ex)
            {
                return ResultadoOperacion<CompetenciaDto>.SetError(ex.Message);
            }
        }

        public async Task<ResultadoOperacion<bool>> EliminarAsync(int id)
        {
            try
            {
                var entidad = await _context.Competencias.FindAsync(id);

                if (entidad == null)
                {
                    return ResultadoOperacion<bool>.SetError($"No se encontr� la competencia con ID {id}.");
                }

                // Verificar si tiene capacidades relacionadas
                bool tieneRelacionados = await _context.Capacidades.AnyAsync(x => x.CompetenciaId == id);

                if (tieneRelacionados)
                {
                    return ResultadoOperacion<bool>.SetError("No se puede eliminar la competencia porque tiene capacidades relacionadas.");
                }

                _context.Competencias.Remove(entidad);
                await _context.SaveChangesAsync();

                return ResultadoOperacion<bool>.SetExito(true);

            }
            catch (Exception ex)
            {
                return ResultadoOperacion<bool>.SetError(ex.Message);
            }
        }

        public async Task<ResultadoOperacion<List<CompetenciaDto>>> ListarAsync()
        {
            try
            {
                var lista = await _context.Competencias.ToListAsync();
                var listaDto = lista.Select(x => x.toDto()).ToList();

                return ResultadoOperacion<List<CompetenciaDto>>.SetExito(listaDto);
            }
            catch (Exception ex)
            {
                return ResultadoOperacion<List<CompetenciaDto>>.SetError(ex.Message);
            }
        }

        public async Task<ResultadoOperacion<CompetenciaDto>> ModificarAsync(int id, CompetenciaDto dto)
        {
            try
            {
                var entidad = await _context.Competencias.FindAsync(id);

                if (entidad == null)
                {
                    return ResultadoOperacion<CompetenciaDto>.SetError($"No se encontró la competencia con ID {id}.");
                }

                // Aplicar cambios
                entidad = dto.toEntidadEnModificacion(entidad);

                // Validar
                var validacion = entidad.Validar();
                if (!validacion.Exito)
                {
                    return ResultadoOperacion<CompetenciaDto>.SetError(validacion.Mensaje);
                }

                // Validar duplicado: mismo nombre en la misma área
                var existe = await _context.Competencias
                    .Where(c => c.Nombre == entidad.Nombre &&
                                c.AreaCurricularId == entidad.AreaCurricularId &&
                                c.CompetenciaId != id)
                    .ToListAsync();

                if (existe.Any())
                {
                    return ResultadoOperacion<CompetenciaDto>.SetError("Ya existe otra competencia con este nombre en el área curricular seleccionada.");
                }

                // Actualizar en BD
                _context.Competencias.Update(entidad);
                await _context.SaveChangesAsync();

                return ResultadoOperacion<CompetenciaDto>.SetExito(entidad.toDto());
            }
            catch (Exception ex)
            {
                return ResultadoOperacion<CompetenciaDto>.SetError(ex.Message);
            }
        }

        public async Task<ResultadoOperacion<CompetenciaDto>> ObtenerAsync(int id)
        {
            try
            {
                var entidad = await _context.Competencias.FindAsync(id);

                if (entidad == null)
                {
                    return ResultadoOperacion<CompetenciaDto>.SetError($"No se encontró la competencia con ID {id}.");
                }

                var dto = entidad.toDto();

                return ResultadoOperacion<CompetenciaDto>.SetExito(dto);
            }
            catch (Exception ex)
            {
                return ResultadoOperacion<CompetenciaDto>.SetError(ex.Message);
            }
        }
    }
}