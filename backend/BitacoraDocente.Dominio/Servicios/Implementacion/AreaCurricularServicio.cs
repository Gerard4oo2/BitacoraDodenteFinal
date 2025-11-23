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
    public class AreaCurricularServicio : IAreaCurricularServicio
    {
        private readonly AppDbContext _context;

        // Inyectando el DbSet<Planificacion> para acceder a la base de datos.
        public AreaCurricularServicio(AppDbContext context)
        {
            _context = context;
        }

        public async Task<ResultadoOperacion<AreaCurricularDto>> AgregarAsync(AreaCurricularDto dto)
        {
            try
            {
                if (dto == null)
                {
                    return ResultadoOperacion<AreaCurricularDto>.SetError("El dto es nulo.");
                }

                var entidad = dto.toEntidad();

                //Validando mi entidad.
                var validacion = entidad.Validar();
                if (!validacion.Exito)
                {
                    return ResultadoOperacion<AreaCurricularDto>.SetError(validacion.Mensaje);
                }

                //Verificando si exite la razón social
                var existe = await _context.AreasCurriculares.Where(e => e.Nombre == entidad.Nombre).ToListAsync();
                if (existe.Any())
                {
                    return ResultadoOperacion<AreaCurricularDto>.SetError("La área curricular con este nombre ya existe.");
                }

                //Guardando mi entidad.
                await _context.AreasCurriculares.AddAsync(entidad);
                await _context.SaveChangesAsync();

                //Retornando el dto.
                dto = entidad.toDto();
                return ResultadoOperacion<AreaCurricularDto>.SetExito(dto);

            }
            catch (Exception ex)
            {
                return ResultadoOperacion<AreaCurricularDto>.SetError(ex.Message);
            }
        }

        public async Task<ResultadoOperacion<bool>> EliminarAsync(int id)
        {
            try
            {
                //Recupero de la BD.
                var entidad = await _context.AreasCurriculares.FindAsync(id);

                if (entidad == null)
                {
                    return ResultadoOperacion<bool>.SetError($"No se encontró la área curricular con {id}");
                }

                // Verificar si no tiene hijos.
                // bool tieneRelacionados = await _context.Desempenios.AnyAsync(x => x.EstudianteId == id); (proximamente...)
                bool tieneRelacionados = false; // por el momento, se queda en false.

                if (tieneRelacionados)
                {
                    return ResultadoOperacion<bool>.SetError("Este estudiante tiene elementos relacionados. No se puede eliminar.");
                }

                //Elimino el registro.
                _context.AreasCurriculares.Remove(entidad);
                await _context.SaveChangesAsync();

                return ResultadoOperacion<bool>.SetExito(true);

            }
            catch (Exception ex)
            {
                return ResultadoOperacion<bool>.SetError(ex.Message);
            }
        }

        public async Task<ResultadoOperacion<List<AreaCurricularDto>>> ListarAsync()
        {
            try
            {
                var lista = await _context.AreasCurriculares.ToListAsync();
                var listaDto = lista.Select(x => x.toDto()).ToList();
                return ResultadoOperacion<List<AreaCurricularDto>>.SetExito(listaDto);

            }
            catch (Exception ex)
            {
                return ResultadoOperacion<List<AreaCurricularDto>>.SetError(ex.Message);
            }
        }

        public async Task<ResultadoOperacion<AreaCurricularDto>> ModificarAsync(int id, AreaCurricularDto dto)
        {
            try
            {
                var entidad = await _context.AreasCurriculares.FindAsync(id);

                if (entidad == null)
                {
                    return ResultadoOperacion<AreaCurricularDto>.SetError($"No se encontró la área curricular con {id}");
                }

                //Asignamos los nuevos valores.
                entidad = dto.toEntidadEnModificacion(entidad);

                //Validando mi entidad.
                var validacion = entidad.Validar();
                if (!validacion.Exito)
                {
                    return ResultadoOperacion<AreaCurricularDto>.SetError(validacion.Mensaje);
                }

                //Busco un duplicado.
                var existe = await _context.AreasCurriculares.Where(e => e.Nombre == entidad.Nombre && e.AreaCurricularId != id).ToListAsync();
                if (existe.Any())
                {
                    return ResultadoOperacion<AreaCurricularDto>.SetError("La área curricular con este nombre ya existe.");
                }


                //Actualizo y salvo los cambios.
                _context.AreasCurriculares.Update(entidad);
                await _context.SaveChangesAsync();

                return ResultadoOperacion<AreaCurricularDto>.SetExito(entidad.toDto());

            }
            catch (Exception ex)
            {
                return ResultadoOperacion<AreaCurricularDto>.SetError(ex.Message);
            }
        }

        public async Task<ResultadoOperacion<AreaCurricularDto>> ObtenerAsync(int id)
        {
            try
            {
                //Leyendo la entidad desde el repositorio (DB)
                var entidad = await _context.AreasCurriculares.FindAsync(id);
                if (entidad == null)
                {
                    return ResultadoOperacion<AreaCurricularDto>.SetError($"Área curricular con ID {id} no encontrado.");
                }

                //Mapeo mi dto
                var dto = entidad.toDto();

                //Retorno mi dto
                return ResultadoOperacion<AreaCurricularDto>.SetExito(dto);

            }
            catch (Exception ex)
            {
                return ResultadoOperacion<AreaCurricularDto>.SetError(ex.Message);
            }
        }
    }
}
