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
    public class CapacidadServicio : ICapacidadServicio
    {
        private readonly AppDbContext _context;

        public CapacidadServicio(AppDbContext context)
        {
            _context = context;
        }

        public async Task<ResultadoOperacion<CapacidadDto>> AgregarAsync(CapacidadDto dto)
        {
            try
            {
                if (dto == null)
                {
                    return ResultadoOperacion<CapacidadDto>.SetError("El dto es nulo.");
                }

                var entidad = dto.toEntidad();

                // Validaci�n del modelo
                var validacion = entidad.Validar();
                if (!validacion.Exito)
                {
                    return ResultadoOperacion<CapacidadDto>.SetError(validacion.Mensaje);
                }

                // Duplicado: misma capacidad en la misma competencia
                var existe = await _context.Capacidades
                    .Where(c => c.Nombre == entidad.Nombre && c.CompetenciaId == entidad.CompetenciaId)
                    .ToListAsync();

                if (existe.Count != 0)
                {
                    return ResultadoOperacion<CapacidadDto>.SetError("Ya existe una capacidad con este nombre en la competencia seleccionada.");
                }

                await _context.Capacidades.AddAsync(entidad);
                await _context.SaveChangesAsync();

                dto = entidad.toDto();

                return ResultadoOperacion<CapacidadDto>.SetExito(dto);
            }
            catch (Exception ex)
            {
                return ResultadoOperacion<CapacidadDto>.SetError(ex.Message);
            }
        }

        public async Task<ResultadoOperacion<bool>> EliminarAsync(int id)
        {
            try
            {
                var entidad = await _context.Capacidades.FindAsync(id);

                if (entidad == null)
                {
                    return ResultadoOperacion<bool>.SetError($"No se encontró la capacidad con ID {id}.");
                }

                _context.Capacidades.Remove(entidad);
                await _context.SaveChangesAsync();

                return ResultadoOperacion<bool>.SetExito(true);
            }
            catch (Exception ex)
            {
                return ResultadoOperacion<bool>.SetError(ex.Message);
            }
        }

        public async Task<ResultadoOperacion<List<CapacidadDto>>> ListarAsync()
        {
            try
            {
                var lista = await _context.Capacidades.ToListAsync();
                var listaDto = lista.Select(c => c.toDto()).ToList();

                return ResultadoOperacion<List<CapacidadDto>>.SetExito(listaDto);
            }
            catch (Exception ex)
            {
                return ResultadoOperacion<List<CapacidadDto>>.SetError(ex.Message);
            }
        }

        public async Task<ResultadoOperacion<CapacidadDto>> ModificarAsync(int id, CapacidadDto dto)
        {
            try
            {
                var entidad = await _context.Capacidades.FindAsync(id);

                if (entidad == null)
                {
                    return ResultadoOperacion<CapacidadDto>.SetError($"No se encontró la capacidad con ID {id}.");
                }

                // Aplicar cambios
                entidad = dto.toEntidadEnModificacion(entidad);

                // Validaci�n
                var validacion = entidad.Validar();
                if (!validacion.Exito)
                {
                    return ResultadoOperacion<CapacidadDto>.SetError(validacion.Mensaje);
                }

                // Validar duplicados
                var existe = await _context.Capacidades
                    .Where(c => c.Nombre == entidad.Nombre &&
                                c.CompetenciaId == entidad.CompetenciaId &&
                                c.CapacidadId != id)
                    .ToListAsync();

                if (existe.Count != 0)
                {
                    return ResultadoOperacion<CapacidadDto>.SetError("Ya existe otra capacidad con este nombre en la competencia seleccionada.");
                }

                _context.Capacidades.Update(entidad);
                await _context.SaveChangesAsync();

                return ResultadoOperacion<CapacidadDto>.SetExito(entidad.toDto());
            }
            catch (Exception ex)
            {
                return ResultadoOperacion<CapacidadDto>.SetError(ex.Message);
            }
        }

        public async Task<ResultadoOperacion<CapacidadDto>> ObtenerAsync(int id)
        {
            try
            {
                var entidad = await _context.Capacidades.FindAsync(id);

                if (entidad == null)
                {
                    return ResultadoOperacion<CapacidadDto>.SetError($"No se encontró la capacidad con ID {id}.");
                }

                var dto = entidad.toDto();

                return ResultadoOperacion<CapacidadDto>.SetExito(dto);
            }
            catch (Exception ex)
            {
                return ResultadoOperacion<CapacidadDto>.SetError(ex.Message);
            }
        }
    }
}
