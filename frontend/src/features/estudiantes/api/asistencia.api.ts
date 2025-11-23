import { api } from "../../../services/apiClient";

// Obtiene el resumen de asistencia del año actual
export async function obtenerAsistenciaActual(estudianteId: number) {
  const r = await api.get(`/estudiante/${estudianteId}/asistencia/actual`);
  return r.data; // AsistenciaResumenDto
}

// Opcional: obtener asistencia por año
export async function obtenerAsistenciaPorAnio(estudianteId: number, anio: number) {
  const r = await api.get(`/estudiante/${estudianteId}/asistencia/${anio}`);
  return r.data;
}
