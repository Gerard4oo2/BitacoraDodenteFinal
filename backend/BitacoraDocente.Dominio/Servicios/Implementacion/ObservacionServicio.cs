using BitacoraDocente.Dominio.Extensiones;
using BitacoraDocente.Intercambio.Dto;
using BitacoraDocente.Intercambio.Dto.General;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BitacoraDocente.Dominio.Servicios.Implementacion
{
    public class ObservacionServicio : IObservacionServicio
    {
        private readonly AppDbContext _context;

        public ObservacionServicio(AppDbContext context)
        {
            _context = context;
        }

        public async Task<ResultadoOperacion<ObservacionDto>> AgregarAsync(ObservacionDto dto)
        {
            try
            {
                if (dto == null)
                {
                    return ResultadoOperacion<ObservacionDto>.SetError("El dto es nulo.");
                }

                var entidad = dto.toEntidad();

                await _context.Observaciones.AddAsync(entidad);
                await _context.SaveChangesAsync();

                dto = entidad.toDto();
                return ResultadoOperacion<ObservacionDto>.SetExito(dto);
            }
            catch (Exception ex)
            {
                return ResultadoOperacion<ObservacionDto>.SetError(ex.Message);
            }
        }

        public async Task<ResultadoOperacion<bool>> EliminarAsync(int id)
        {
            try
            {
                var entidad = await _context.Observaciones.FindAsync(id);

                if (entidad == null)
                {
                    return ResultadoOperacion<bool>.SetError($"No se encontró la observación con ID {id}.");
                }

                _context.Observaciones.Remove(entidad);
                await _context.SaveChangesAsync();

                return ResultadoOperacion<bool>.SetExito(true);
            }
            catch (Exception ex)
            {
                return ResultadoOperacion<bool>.SetError(ex.Message);
            }
        }

        public async Task<ResultadoOperacion<List<ObservacionDto>>> ListarAsync()
        {
            try
            {
                var lista = await _context.Observaciones.ToListAsync();
                var listaDto = lista.Select(x => x.toDto()).ToList();

                return ResultadoOperacion<List<ObservacionDto>>.SetExito(listaDto);
            }
            catch (Exception ex)
            {
                return ResultadoOperacion<List<ObservacionDto>>.SetError(ex.Message);
            }
        }

        public async Task<ResultadoOperacion<ObservacionDto>> ModificarAsync(int id, ObservacionDto dto)
        {
            try
            {
                var entidad = await _context.Observaciones.FindAsync(id);

                if (entidad == null)
                {
                    return ResultadoOperacion<ObservacionDto>.SetError($"No se encontró la observaci�n con ID {id}.");
                }

                // Asignamos nuevos valores
                entidad = dto.toEntidadEnModificacion(entidad);

                _context.Observaciones.Update(entidad);
                await _context.SaveChangesAsync();

                return ResultadoOperacion<ObservacionDto>.SetExito(entidad.toDto());
            }
            catch (Exception ex)
            {
                return ResultadoOperacion<ObservacionDto>.SetError(ex.Message);
            }
        }

        public async Task<ResultadoOperacion<ObservacionDto>> ObtenerAsync(int id)
        {
            try
            {
                var entidad = await _context.Observaciones.FindAsync(id);

                if (entidad == null)
                {
                    return ResultadoOperacion<ObservacionDto>.SetError($"Observación con ID {id} no encontrada.");
                }

                var dto = entidad.toDto();

                return ResultadoOperacion<ObservacionDto>.SetExito(dto);
            }
            catch (Exception ex)
            {
                return ResultadoOperacion<ObservacionDto>.SetError(ex.Message);
            }
        }
    }
}
