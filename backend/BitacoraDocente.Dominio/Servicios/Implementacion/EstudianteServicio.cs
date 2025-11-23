using BitacoraDocente.Comun.Enumeracion;
using BitacoraDocente.Dominio.Extensiones;
using BitacoraDocente.Dominio.Modelo;
using BitacoraDocente.Intercambio.Dto;
using BitacoraDocente.Intercambio.Dto.Funcionalidades;
using BitacoraDocente.Intercambio.Dto.General;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BitacoraDocente.Dominio.Servicios.Implementacion
{
    public class EstudianteServicio : IEstudianteServicio
    {
        private readonly AppDbContext _context;

        // Inyectando el DbSet<Estudiante> para acceder a la base de datos.
        public EstudianteServicio(AppDbContext context)
        {
            _context = context;
        }

        public async Task<ResultadoOperacion<EstudianteDto>> AgregarAsync(EstudianteDto dto)
        {
            try
            {
                if (dto == null)
                {
                    return ResultadoOperacion<EstudianteDto>.SetError("El dto es nulo.");
                }

                var entidad = dto.toEntidad();

                //Validando mi entidad.
                var validacion = entidad.Validar();
                if (!validacion.Exito)
                {
                    return ResultadoOperacion<EstudianteDto>.SetError(validacion.Mensaje);
                }

                //Verificando si exite la razón social
                var existe = await _context.Estudiantes.Where(e => e.NumeroDocumento == entidad.NumeroDocumento).ToListAsync();
                if (existe.Any())
                {
                    return ResultadoOperacion<EstudianteDto>.SetError("El estudiante con este numero de documento ya existe.");
                }

                //Guardando mi entidad.
                await _context.Estudiantes.AddAsync(entidad);
                await _context.SaveChangesAsync();

                //Retornando el dto.
                dto = entidad.toDto();
                return ResultadoOperacion<EstudianteDto>.SetExito(dto);

            }
            catch (Exception ex)
            {
                return ResultadoOperacion<EstudianteDto>.SetError(ex.Message);
            }
        }

        public async Task<ResultadoOperacion<bool>> EliminarAsync(int id)
        {
            try
            {
                //Recupero de la BD.
                var entidad = await _context.Estudiantes.FindAsync(id);

                if (entidad == null)
                {
                    return ResultadoOperacion<bool>.SetError($"No se encontró el estudiante con {id}");
                }

                // Verificar si no tiene hijos.
                bool tieneRelacionados = await _context.Desempenios.AnyAsync(x => x.EstudianteId == id);

                if (tieneRelacionados)
                {
                    return ResultadoOperacion<bool>.SetError("Este estudiante tiene elementos relacionados. No se puede eliminar.");
                }

                //Elimino el registro.
                _context.Estudiantes.Remove(entidad);
                await _context.SaveChangesAsync();

                return ResultadoOperacion<bool>.SetExito(true);

            }
            catch (Exception ex)
            {
                return ResultadoOperacion<bool>.SetError(ex.Message);
            }
        }

        public async Task<ResultadoOperacion<List<EstudianteDto>>> ListarAsync()
        {
            try
            {
                var lista = await _context.Estudiantes.ToListAsync();
                var listaDto = lista.Select(x => x.toDto()).ToList();
                return ResultadoOperacion<List<EstudianteDto>>.SetExito(listaDto);

            }
            catch (Exception ex)
            {
                return ResultadoOperacion<List<EstudianteDto>>.SetError(ex.Message);
            }
        }

        public async Task<ResultadoOperacion<EstudianteDto>> ModificarAsync(int id, EstudianteDto dto)
        {
            try
            {
                var entidad = await _context.Estudiantes.FindAsync(id);

                if (entidad == null)
                {
                    return ResultadoOperacion<EstudianteDto>.SetError($"No se encontró el cliente con {id}");
                }

                //Asignamos los nuevos valores.
                entidad = dto.toEntidadEnModificacion(entidad);

                //Validando mi entidad.
                var validacion = entidad.Validar();
                if (!validacion.Exito)
                {
                    return ResultadoOperacion<EstudianteDto>.SetError(validacion.Mensaje);
                }

                //Busco un duplicado.
                var existe = await _context.Estudiantes.Where(e => e.NumeroDocumento == entidad.NumeroDocumento && e.EstudianteId != id).ToListAsync();
                if (existe.Any())
                {
                    return ResultadoOperacion<EstudianteDto>.SetError("El estudiante con este numero de documento ya existe.");
                }


                //Actualizo y salvo los cambios.
                _context.Estudiantes.Update(entidad);
                await _context.SaveChangesAsync();

                return ResultadoOperacion<EstudianteDto>.SetExito(entidad.toDto());

            }
            catch (Exception ex)
            {
                return ResultadoOperacion<EstudianteDto>.SetError(ex.Message);
            }
        }

        public async Task<ResultadoOperacion<EstudianteDto>> ObtenerAsync(int id)
        {
            try
            {
                //Leyendo la entidad desde el repositorio (DB)
                var entidad = await _context.Estudiantes.FindAsync(id);
                if (entidad == null)
                {
                    return ResultadoOperacion<EstudianteDto>.SetError($"Estudiante con ID {id} no encontrado.");
                }

                //Mapeo mi dto
                var dto = entidad.toDto();

                //Retorno mi dto
                return ResultadoOperacion<EstudianteDto>.SetExito(dto);

            }
            catch (Exception ex)
            {
                return ResultadoOperacion<EstudianteDto>.SetError(ex.Message);
            }
        }

        private (DateOnly Inicio, DateOnly Fin) RangoBimestre(int anio, int bimestre)
        {
            return bimestre switch
            {
                1 => (new DateOnly(anio, 1, 1), new DateOnly(anio, 3, 31)),
                2 => (new DateOnly(anio, 4, 1), new DateOnly(anio, 6, 30)),
                3 => (new DateOnly(anio, 7, 1), new DateOnly(anio, 9, 30)),
                4 => (new DateOnly(anio, 10, 1), new DateOnly(anio, 12, 31)),
                _ => throw new ArgumentOutOfRangeException(nameof(bimestre))
            };
        }

        private string ConvertirPorcentajeALetra(double porcentaje)
        {
            if (porcentaje >= 67) return "A";
            if (porcentaje >= 34) return "B";
            return "C";
        }

        private string CalcularNotaBimestre(IEnumerable<Sesion> sesiones,int estudianteId)
        {
            int totalCapacidades = 0;
            int capacidadesLogradas = 0;

            foreach (var sesion in sesiones)
            {
                // obtener asistencia
                var asistencia = sesion.Asistencias.FirstOrDefault(a => a.EstudianteId == estudianteId);

                bool falto = asistencia == null || asistencia.Estado == TipoAsistencia.FALTA || asistencia.Estado == TipoAsistencia.FALTA_JUSTIFICADA;

                // obtener capacidades evaluadas
                var desempenios = sesion.Desempenios.Where(d => d.EstudianteId == estudianteId).ToList();

                int capacidadesEvaluadas = desempenios.Count;

                if (capacidadesEvaluadas == 0)
                    continue;

                totalCapacidades += capacidadesEvaluadas;

                if (falto)
                {
                    // faltó = 0 logradas
                    continue;
                }

                capacidadesLogradas += desempenios.Count(d => d.EstaLogrado);
            }

            if (totalCapacidades == 0)
                return "C";

            double porcentaje = (capacidadesLogradas * 100.0) / totalCapacidades;

            return ConvertirPorcentajeALetra(porcentaje);
        }

        /*
        public async Task<ResultadoOperacion<NotaResumenDto>> ObtenerNotasPorAreaYAnioAsync(int estudianteId, int areaCurricularId, int anioEscolar)
        {
            try
            {
                var resumen = new NotaResumenDto();

                var planificacion = await _context.Planificaciones
                    .Where(p => p.AreaCurricularId == areaCurricularId && p.AnioEscolar == anioEscolar)
                    .Include(p => p.UnidadesDidacticas).ThenInclude(u => u.Sesiones).ThenInclude(s => s.Desempenios)
                    .Include(p => p.UnidadesDidacticas).ThenInclude(u => u.Sesiones).ThenInclude(s => s.Asistencias)
                    .FirstOrDefaultAsync();

                if (planificacion == null)
                    return ResultadoOperacion<NotaResumenDto>.SetError($"No se encontró notas del estudiante con id {estudianteId}.");

                for (int b = 1; b <= 4; b++)
                {
                    var (ini, fin) = RangoBimestre(anioEscolar, b);

                    var sesionesBimestre = planificacion.UnidadesDidacticas
                        .SelectMany(u => u.Sesiones)
                        .Where(s => s.Fecha >= ini && s.Fecha <= fin)
                        .ToList();

                    string notaBim = CalcularNotaBimestre(sesionesBimestre, estudianteId);

                    resumen.Detalle.Add(new NotaDetalleDto
                    {
                        Bimestre = b,
                        Nota = notaBim
                    });
                }

                // Promedio final = nota del último bimestre
                resumen.PromedioFinal = resumen.Detalle.Last().Nota;

                return ResultadoOperacion<NotaResumenDto>.SetExito(resumen);
            }
            catch (Exception ex)
            {
                return ResultadoOperacion<NotaResumenDto>.SetError(ex.Message);
            }
        }

        */

        public async Task<NotaResumenDto> ObtenerNotasPorAreaYAnioAsync(int estudianteId, int areaCurricularId, int anioEscolar)
        {
            var resumen = new NotaResumenDto();

            var planificacion = await _context.Planificaciones
                .Where(p => p.AreaCurricularId == areaCurricularId &&
                            p.AnioEscolar == anioEscolar)
                .Include(p => p.UnidadesDidacticas)
                    .ThenInclude(u => u.Sesiones)
                        .ThenInclude(s => s.Desempenios)
                .Include(p => p.UnidadesDidacticas)
                    .ThenInclude(u => u.Sesiones)
                        .ThenInclude(s => s.Asistencias)
                .FirstOrDefaultAsync();

            if (planificacion == null)
                return resumen;

            for (int b = 1; b <= 4; b++)
            {
                var (ini, fin) = RangoBimestre(anioEscolar, b);

                var sesionesBimestre = planificacion.UnidadesDidacticas
                    .SelectMany(u => u.Sesiones)
                    .Where(s => s.Fecha >= ini && s.Fecha <= fin)
                    .ToList();

                string notaBim = CalcularNotaBimestre(sesionesBimestre, estudianteId);

                resumen.Detalle.Add(new NotaDetalleDto
                {
                    Bimestre = b,
                    Nota = notaBim
                });
            }

            // Promedio final = nota del último bimestre
            resumen.PromedioFinal = resumen.Detalle.Last().Nota;

            return resumen;
        }

        public async Task<ResultadoOperacion<NotasAnualesDto>> ObtenerNotasPorAnioAsync(int estudianteId, int anioEscolar)
        {
            try
            {
                var dto = new NotasAnualesDto
                {
                    AnioEscolar = anioEscolar,
                    Planificaciones = new List<NotaPlanificacionDto>()
                };

                var planificaciones = await _context.Planificaciones.Where(p => p.AnioEscolar == anioEscolar)
                    .Include(p => p.AreaCurricular)
                    .Include(p => p.UnidadesDidacticas)
                        .ThenInclude(u => u.Sesiones)
                            .ThenInclude(s => s.Desempenios)
                    .Include(p => p.UnidadesDidacticas)
                        .ThenInclude(u => u.Sesiones)
                            .ThenInclude(s => s.Asistencias)
                    .ToListAsync();

                foreach (var p in planificaciones)
                {
                    var notas = await ObtenerNotasPorAreaYAnioAsync(estudianteId, p.AreaCurricularId, anioEscolar);

                    dto.Planificaciones.Add(new NotaPlanificacionDto
                    {
                        PlanificacionId = p.PlanificacionId,
                        AreaCurricular = p.AreaCurricular.Nombre,
                        Nota = notas
                    });
                }

                return ResultadoOperacion<NotasAnualesDto>.SetExito(dto);
            }
            catch (Exception ex)
            {
                return ResultadoOperacion<NotasAnualesDto>.SetError(ex.Message);
            }
        }

        public async Task<ResultadoOperacion<AsistenciaResumenDto>> ObtenerAsistenciaDelAnioAsync(int estudianteId, int anioEscolar)
        {
            try
            {
                var resumen = new AsistenciaResumenDto();

                // 1. Obtener TODAS las planificaciones del año
                var planificaciones = await _context.Planificaciones.Where(p => p.AnioEscolar == anioEscolar)
                    .Include(p => p.UnidadesDidacticas)
                        .ThenInclude(u => u.Sesiones)
                            .ThenInclude(s => s.Asistencias)
                    .ToListAsync();

                // 2. Obtener TODAS las sesiones del año
                var sesiones = planificaciones
                    .SelectMany(p => p.UnidadesDidacticas).SelectMany(u => u.Sesiones).ToList();

                resumen.TotalSesiones = sesiones.Count;

                // 3. Recorrer sesión por sesión
                foreach (var sesion in sesiones)
                {
                    var asistencia = sesion.Asistencias
                        .FirstOrDefault(a => a.EstudianteId == estudianteId);

                    if (asistencia == null)
                    {
                        // Si no hay registro, cuenta como falta
                        resumen.SinAsitencia++;
                        continue;
                    }

                    switch (asistencia.Estado)
                    {
                        case TipoAsistencia.ASISTIO:
                            resumen.Asistencias++;
                            break;

                        case TipoAsistencia.TARDANZA:
                            resumen.Tardanzas++;
                            break;

                        case TipoAsistencia.TARDANZA_JUSTIFICADA:
                            resumen.TardanzasJustificadas++;
                            break;

                        case TipoAsistencia.FALTA:
                            resumen.Faltas++;
                            break;

                        case TipoAsistencia.FALTA_JUSTIFICADA:
                            resumen.FaltasJustificadas++;
                            break;

                        default:
                            resumen.SinAsitencia++;
                            break;
                    }
                }

                // 4. Calcular porcentajes
                if (resumen.TotalSesiones > 0)
                {
                    resumen.PorcentajeAsistencia = ((double)resumen.Asistencias * 100.0) / resumen.TotalSesiones;

                    resumen.PorcentajeFalta =
                        ((double)(resumen.Faltas + resumen.FaltasJustificadas) * 100.0)
                        / resumen.TotalSesiones;
                }

                return ResultadoOperacion<AsistenciaResumenDto>.SetExito(resumen);
            }
            catch (Exception ex)
            {
                return ResultadoOperacion<AsistenciaResumenDto>.SetError(ex.Message);

            }
        }

        public async Task<ResultadoOperacion<AsistenciaResumenDto>> ObtenerAsistenciaResumenAsync(int estudianteId, int areaCurricularId, int anioEscolar)
        {
            try
            {
                var resumen = new AsistenciaResumenDto();

                // 1. Obtener la planificación (área + año)
                var planificacion = await _context.Planificaciones
                    .Where(p => p.AreaCurricularId == areaCurricularId && p.AnioEscolar == anioEscolar)
                    .Include(p => p.UnidadesDidacticas)
                        .ThenInclude(u => u.Sesiones).ThenInclude(s => s.Asistencias)
                    .FirstOrDefaultAsync();

                if (planificacion == null)
                    return ResultadoOperacion<AsistenciaResumenDto>.SetError($"No se encontró asistencias del estudiante con id {estudianteId}.");

                // 2. Todas las sesiones de la planificación
                var sesiones = planificacion.UnidadesDidacticas.SelectMany(u => u.Sesiones).ToList();
                resumen.TotalSesiones = sesiones.Count;

                // 3. Recorrer cada sesión y contar la asistencia del estudiante
                foreach (var sesion in sesiones)
                {
                    var asistencia = sesion.Asistencias
                        .FirstOrDefault(a => a.EstudianteId == estudianteId);

                    // Si no hay registro de asistencia, puedes:
                    // - contarlo como falta no justificada
                    // - o ignorarlo
                    // Aquí lo consideraré falta no justificada:
                    if (asistencia == null)
                    {
                        resumen.SinAsitencia++;
                        continue;
                    }

                    switch (asistencia.Estado)
                    {
                        case TipoAsistencia.ASISTIO:
                            resumen.Asistencias++;
                            break;

                        case TipoAsistencia.TARDANZA:
                            resumen.Tardanzas++;
                            break;

                        case TipoAsistencia.TARDANZA_JUSTIFICADA:
                            resumen.TardanzasJustificadas++;
                            break;

                        case TipoAsistencia.FALTA:
                            resumen.Faltas++;
                            break;

                        case TipoAsistencia.FALTA_JUSTIFICADA:
                            resumen.FaltasJustificadas++;
                            break;

                        default:
                            // Si llega un estado desconocido, por seguridad lo tratamos como falta
                            resumen.SinAsitencia++;
                            break;
                    }
                }

                // 4. Cálculo de porcentajes
                if (resumen.TotalSesiones > 0)
                {
                    // Puedes decidir si tardanza cuenta como asistencia parcial o no.
                    // Aquí considero solo Asistencias como "presentes".
                    resumen.PorcentajeAsistencia =
                        ((resumen.Asistencias + resumen.Tardanzas + resumen.TardanzasJustificadas) * 100.0) / resumen.TotalSesiones;

                    // Para porcentaje de falta normalmente se consideran todas las faltas,
                    // justificadas o no. Si solo quieres no justificadas, cambia la suma.
                    int totalFaltas = resumen.Faltas + resumen.FaltasJustificadas;

                    resumen.PorcentajeFalta =
                        (totalFaltas * 100.0) / resumen.TotalSesiones;
                }

                return ResultadoOperacion<AsistenciaResumenDto>.SetExito(resumen);

            }
            catch (Exception ex)
            {
                return ResultadoOperacion<AsistenciaResumenDto>.SetError(ex.Message);
            }
        }

        /*
        public async Task<ResultadoOperacion<EstudianteResumenDto>> ObtenerResumenEstudianteAsync(int estudianteId, int areaCurricularId, int anioEscolar)
        {
            try
            {
                var estudiante = await _context.Estudiantes.Where(e => e.EstudianteId == estudianteId).FirstAsync();
                var dtoEstudiante = estudiante.toDto();

                var notas = await ObtenerNotasPorAreaYAnioAsync(estudianteId, areaCurricularId, anioEscolar);
                var asistencia = await ObtenerAsistenciaResumenAsync(estudianteId, areaCurricularId, anioEscolar);

                var dtoResumenEstudiante = new EstudianteResumenDto
                {
                    TipoDocumentoDto = dtoEstudiante.TipoDocumentoDto,
                    NumeroDocumento = dtoEstudiante.NumeroDocumento,
                    ApellidoPaterno = dtoEstudiante.ApellidoPaterno,
                    ApellidoMaterno = dtoEstudiante.ApellidoMaterno,
                    Nombre = dtoEstudiante.Nombre,
                    FechaNacimiento = dtoEstudiante.FechaNacimiento,
                    Genero = dtoEstudiante.Genero,
                    NombreTutor = dtoEstudiante.NombreTutor,
                    TelefonoTutor = dtoEstudiante.TelefonoTutor,
                    EstaActivo = dtoEstudiante.EstaActivo,

                    Notas = notas.Datos!,
                    Asistencias = asistencia.Datos!
                };

                return ResultadoOperacion<EstudianteResumenDto>.SetExito(dtoResumenEstudiante);

            } catch (Exception ex)
            {
                return ResultadoOperacion<EstudianteResumenDto>.SetError(ex.Message);
            }
        }

        */
    }
}
