import { api } from "../../../services/apiClient";
import type { PlanificacionDto } from "../../../types/planificacion";
import type { ResultadoOperacion } from "../../../types/resultado";

export async function listarPlanificaciones(): Promise<PlanificacionDto[]> {
    const r = await api.get<ResultadoOperacion<PlanificacionDto[]>>("/planificacion/listar");
    if (!r.data.exito) throw new Error(r.data.mensaje);
    return r.data.datos;
}

export async function obtenerPlanificacion(id: number): Promise<PlanificacionDto> {
    const r = await api.get<ResultadoOperacion<PlanificacionDto>>(`/planificacion/${id}`);
    if (!r.data.exito) throw new Error(r.data.mensaje);
    return r.data.datos;
}

export async function crearPlanificacion(dto: PlanificacionDto): Promise<PlanificacionDto> {
    const r = await api.post<ResultadoOperacion<PlanificacionDto>>("/planificacion", dto);
    if (!r.data.exito) throw new Error(r.data.mensaje);
    return r.data.datos;
}

export async function actualizarPlanificacion(id: number, dto: PlanificacionDto): Promise<PlanificacionDto> {
    const r = await api.put<ResultadoOperacion<PlanificacionDto>>(`/planificacion/${id}`, dto);
    if (!r.data.exito) throw new Error(r.data.mensaje);
    return r.data.datos;
}

export async function eliminarPlanificacion(id: number): Promise<boolean> {
    const r = await api.delete<ResultadoOperacion<boolean>>(`/planificacion/${id}`);
    if (!r.data.exito) throw new Error(r.data.mensaje);
    return r.data.datos;
}
