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
    public class PlanificacionServicio : IPlanificacionServicio
    {
        private readonly AppDbContext _context;

        // Inyectando el DbSet<Planificacion> para acceder a la base de datos.
        public PlanificacionServicio(AppDbContext context)
        {
            _context = context;
        }

        public async Task<ResultadoOperacion<PlanificacionDto>> AgregarAsync(PlanificacionDto dto)
        {
            try
            {
                if (dto == null)
                {
                    return ResultadoOperacion<PlanificacionDto>.SetError("El dto es nulo.");
                }

                var entidad = dto.toEntidad();

                var validacion = entidad.Validar();
                if (!validacion.Exito)
                {
                    return ResultadoOperacion<PlanificacionDto>.SetError(validacion.Mensaje);
                }

                var existe = await _context.Planificaciones.Where(e => e.AreaCurricularId == entidad.AreaCurricularId && e.AnioEscolar == entidad.AnioEscolar).ToListAsync();
                if (existe.Any())
                {
                    return ResultadoOperacion<PlanificacionDto>.SetError("La planificación con esta área curricular y año ya existe.");
                }

                await _context.Planificaciones.AddAsync(entidad);
                await _context.SaveChangesAsync();

                dto = entidad.toDto();
                return ResultadoOperacion<PlanificacionDto>.SetExito(dto);

            }
            catch (Exception ex)
            {
                return ResultadoOperacion<PlanificacionDto>.SetError(ex.Message);
            }
        }

        public async Task<ResultadoOperacion<bool>> EliminarAsync(int id)
        {
            try
            {
                //Recupero de la BD.
                var entidad = await _context.Planificaciones.FindAsync(id);

                if (entidad == null)
                {
                    return ResultadoOperacion<bool>.SetError($"No se encontró una planificación con {id}");
                }

                // Verificar si no tiene hijos.
                bool tieneRelacionados = await _context.UnidadesDidacticas.AnyAsync(x => x.PlanificacionId == id);

                if (tieneRelacionados)
                {
                    return ResultadoOperacion<bool>.SetError("Esta planificación tiene elementos relacionados. No se puede eliminar.");
                }

                //Elimino el registro.
                _context.Planificaciones.Remove(entidad);
                await _context.SaveChangesAsync();

                return ResultadoOperacion<bool>.SetExito(true);

            }
            catch (Exception ex)
            {
                return ResultadoOperacion<bool>.SetError(ex.Message);
            }
        }

        public async Task<ResultadoOperacion<List<PlanificacionDto>>> ListarAsync()
        {
            try
            {
                var lista = await _context.Planificaciones.Include(p => p.AreaCurricular).ToListAsync();
                var listaDto = lista.Select(x => x.toDto()).ToList();
                return ResultadoOperacion<List<PlanificacionDto>>.SetExito(listaDto);

            }
            catch (Exception ex)
            {
                return ResultadoOperacion<List<PlanificacionDto>>.SetError(ex.Message);
            }
        }

        public async Task<ResultadoOperacion<PlanificacionDto>> ModificarAsync(int id, PlanificacionDto dto)
        {
            try
            {
                var entidad = await _context.Planificaciones.FindAsync(id);

                if (entidad == null)
                {
                    return ResultadoOperacion<PlanificacionDto>.SetError($"No se encontró la planificación con {id}");
                }

                //Asignamos los nuevos valores.
                entidad = dto.toEntidadEnModificacion(entidad);

                //Validando mi entidad.
                var validacion = entidad.Validar();
                if (!validacion.Exito)
                {
                    return ResultadoOperacion<PlanificacionDto>.SetError(validacion.Mensaje);
                }

                //Busco un duplicado.
                var existe = await _context.Planificaciones.Where(e => e.AreaCurricularId == entidad.AreaCurricularId && e.AnioEscolar == entidad.AnioEscolar && e.AreaCurricularId != id).ToListAsync();
                if (existe.Any())
                {
                    return ResultadoOperacion<PlanificacionDto>.SetError("La planificación con esta área curricular y año ya existe.");
                }


                //Actualizo y salvo los cambios.
                _context.Planificaciones.Update(entidad);
                await _context.SaveChangesAsync();

                return ResultadoOperacion<PlanificacionDto>.SetExito(entidad.toDto());

            }
            catch (Exception ex)
            {
                return ResultadoOperacion<PlanificacionDto>.SetError(ex.Message);
            }
        }

        public async Task<ResultadoOperacion<PlanificacionDto>> ObtenerAsync(int id)
        {
            try
            {
                //Leyendo la entidad desde el repositorio (DB)
                var entidad = await _context.Planificaciones.FindAsync(id);
                if (entidad == null)
                {
                    return ResultadoOperacion<PlanificacionDto>.SetError($"Planificación con ID {id} no encontrado.");
                }

                //Mapeo mi dto
                var dto = entidad.toDto();

                //Retorno mi dto
                return ResultadoOperacion<PlanificacionDto>.SetExito(dto);

            }
            catch (Exception ex)
            {
                return ResultadoOperacion<PlanificacionDto>.SetError(ex.Message);
            }
        }
    }
}
