import { api } from "../../../services/apiClient";
import type { UnidadDidacticaDto } from "../../../types/unidadDidactica";
import type { ResultadoOperacion } from "../../../types/resultado";

export async function listarUnidadesDidacticas(planificacionId: number): Promise<UnidadDidacticaDto[]> {
    const r = await api.get<ResultadoOperacion<UnidadDidacticaDto[]>>(`/unidad-didactica/listar/${planificacionId}`);
    if (!r.data.exito) throw new Error(r.data.mensaje);
    return r.data.datos;
}

export async function obtenerUnidadDidactica(id: number): Promise<UnidadDidacticaDto> {
    const r = await api.get<ResultadoOperacion<UnidadDidacticaDto>>(`/unidad-didactica/${id}`);
    if (!r.data.exito) throw new Error(r.data.mensaje);
    return r.data.datos;
}

export async function crearUnidadDidactica(dto: UnidadDidacticaDto): Promise<UnidadDidacticaDto> {
    const r = await api.post<ResultadoOperacion<UnidadDidacticaDto>>("/unidad-didactica", dto);
    if (!r.data.exito) throw new Error(r.data.mensaje);
    return r.data.datos;
}

export async function actualizarUnidadDidactica(id: number, dto: UnidadDidacticaDto): Promise<UnidadDidacticaDto> {
    const r = await api.put<ResultadoOperacion<UnidadDidacticaDto>>(`/unidad-didactica/${id}`, dto);
    if (!r.data.exito) throw new Error(r.data.mensaje);
    return r.data.datos;
}

export async function eliminarUnidadDidactica(id: number): Promise<boolean> {
    const r = await api.delete<ResultadoOperacion<boolean>>(`/unidad-didactica/${id}`);
    if (!r.data.exito) throw new Error(r.data.mensaje);
    return r.data.datos;
}