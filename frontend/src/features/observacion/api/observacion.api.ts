import { api } from "../../../services/apiClient";
import type { ObservacionDto } from "../../../types/observacion";
import type { ResultadoOperacion } from "../../../types/resultado";

export async function listarObservaciones(): Promise<ObservacionDto[]> {
    const r = await api.get<ResultadoOperacion<ObservacionDto[]>>("/observacion/listar");
    if (!r.data.exito) throw new Error(r.data.mensaje);
    return r.data.datos;
}

export async function obtenerObservacion(id: number): Promise<ObservacionDto> {
    const r = await api.get<ResultadoOperacion<ObservacionDto>>(`/observacion/${id}`);
    if (!r.data.exito) throw new Error(r.data.mensaje);
    return r.data.datos;
}

export async function crearObservacion(dto: ObservacionDto): Promise<ObservacionDto> {
    const r = await api.post<ResultadoOperacion<ObservacionDto>>("/observacion", dto);
    if (!r.data.exito) throw new Error(r.data.mensaje);
    return r.data.datos;
}

export async function actualizarObservacion(id: number, dto: ObservacionDto): Promise<ObservacionDto> {
    const r = await api.put<ResultadoOperacion<ObservacionDto>>(`/observacion/${id}`, dto);
    if (!r.data.exito) throw new Error(r.data.mensaje);
    return r.data.datos;
}

export async function eliminarObservacion(id: number): Promise<boolean> {
    const r = await api.delete<ResultadoOperacion<boolean>>(`/observacion/${id}`);
    if (!r.data.exito) throw new Error(r.data.mensaje);
    return r.data.datos;
}
