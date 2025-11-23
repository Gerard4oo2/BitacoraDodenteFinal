import { api } from "../../../services/apiClient";

// Obtiene las notas anuales del estudiante
export async function obtenerNotasAnuales(estudianteId: number) {
  const r = await api.get(`/estudiante/${estudianteId}/notas/anual`);
  return r.data; // El backend devuelve NotasAnualesDto
}

// Opcional: obtener notas por año específico
export async function obtenerNotasPorAnio(estudianteId: number, anio: number) {
  const r = await api.get(`/estudiante/${estudianteId}/notas/anual/${anio}`);
  return r.data;
}
