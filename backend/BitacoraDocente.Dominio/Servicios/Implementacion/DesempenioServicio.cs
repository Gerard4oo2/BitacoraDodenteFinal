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
    public class DesempenioServicio : IDesempenioServicio
    {
        private readonly AppDbContext _context;

        public DesempenioServicio(AppDbContext context)
        {
            _context = context;
        }

        public async Task<ResultadoOperacion<DesempenioDto>> AgregarAsync(DesempenioDto dto)
        {
            try
            {
                if (dto == null)
                    return ResultadoOperacion<DesempenioDto>.SetError("El dto es nulo.");

                var entidad = dto.toEntidad();

                var validacion = entidad.Validar();
                if (!validacion.Exito)
                    return ResultadoOperacion<DesempenioDto>.SetError(validacion.Mensaje);

                // Evitar duplicados: misma capacidad, estudiante y sesión
                var existe = await _context.Desempenios
                    .Where(d => d.CapacidadId == entidad.CapacidadId
                             && d.EstudianteId == entidad.EstudianteId
                             && d.SesionId == entidad.SesionId)
                    .ToListAsync();

                if (existe.Count != 0)
                    return ResultadoOperacion<DesempenioDto>.SetError("El desempeño para esta capacidad, estudiante y sesión ya existe.");

                await _context.Desempenios.AddAsync(entidad);
                await _context.SaveChangesAsync();

                dto = entidad.toDto();
                return ResultadoOperacion<DesempenioDto>.SetExito(dto);
            }
            catch (Exception ex)
            {
                return ResultadoOperacion<DesempenioDto>.SetError(ex.Message);
            }
        }

        public async Task<ResultadoOperacion<bool>> EliminarAsync(int id)
        {
            try
            {
                var entidad = await _context.Desempenios.FindAsync(id);

                if (entidad == null)
                    return ResultadoOperacion<bool>.SetError($"No se encontró el desempeño con {id}");

                _context.Desempenios.Remove(entidad);
                await _context.SaveChangesAsync();

                return ResultadoOperacion<bool>.SetExito(true);
            }
            catch (Exception ex)
            {
                return ResultadoOperacion<bool>.SetError(ex.Message);
            }
        }

        public async Task<ResultadoOperacion<List<DesempenioDto>>> ListarAsync()
        {
            try
            {
                var lista = await _context.Desempenios.ToListAsync();
                var listaDto = lista.Select(x => x.toDto()).ToList();
                return ResultadoOperacion<List<DesempenioDto>>.SetExito(listaDto);
            }
            catch (Exception ex)
            {
                return ResultadoOperacion<List<DesempenioDto>>.SetError(ex.Message);
            }
        }

        public async Task<ResultadoOperacion<DesempenioDto>> ModificarAsync(int id, DesempenioDto dto)
        {
            try
            {
                var entidad = await _context.Desempenios.FindAsync(id);

                if (entidad == null)
                    return ResultadoOperacion<DesempenioDto>.SetError($"No se encontró el desempeño con {id}");

                entidad = dto.toEntidadEnModificacion(entidad);

                var validacion = entidad.Validar();
                if (!validacion.Exito)
                    return ResultadoOperacion<DesempenioDto>.SetError(validacion.Mensaje);

                // Evitar duplicados al modificar
                var existe = await _context.Desempenios
                    .Where(d => d.CapacidadId == entidad.CapacidadId
                             && d.EstudianteId == entidad.EstudianteId
                             && d.SesionId == entidad.SesionId
                             && d.DesempenioId != id)
                    .ToListAsync();

                if (existe.Count != 0)
                    return ResultadoOperacion<DesempenioDto>.SetError("Otro desempeño con la misma capacidad, estudiante y sesión ya existe.");

                _context.Desempenios.Update(entidad);
                await _context.SaveChangesAsync();

                return ResultadoOperacion<DesempenioDto>.SetExito(entidad.toDto());
            }
            catch (Exception ex)
            {
                return ResultadoOperacion<DesempenioDto>.SetError(ex.Message);
            }
        }

        public async Task<ResultadoOperacion<DesempenioDto>> ObtenerAsync(int id)
        {
            try
            {
                var entidad = await _context.Desempenios.FindAsync(id);
                if (entidad == null)
                    return ResultadoOperacion<DesempenioDto>.SetError($"Desempeño con ID {id} no encontrado.");

                var dto = entidad.toDto();
                return ResultadoOperacion<DesempenioDto>.SetExito(dto);
            }
            catch (Exception ex)
            {
                return ResultadoOperacion<DesempenioDto>.SetError(ex.Message);
            }
        }
    }
}