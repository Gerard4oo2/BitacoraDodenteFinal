import { api } from "../../../services/apiClient";
import type { EstudianteDto } from "../../../types/estudiante";
import type { ResultadoOperacion } from "../../../types/resultado";

export async function listarEstudiantes(): Promise<EstudianteDto[]> {
    const r = await api.get<ResultadoOperacion<EstudianteDto[]>>("/estudiante/listar");
    if (!r.data.exito) throw new Error(r.data.mensaje);
    return r.data.datos;
}

export async function obtenerEstudiante(id: number): Promise<EstudianteDto> {
    const r = await api.get<ResultadoOperacion<EstudianteDto>>(`/estudiante/${id}`);
    if (!r.data.exito) throw new Error(r.data.mensaje);
    return r.data.datos;
}

export async function crearEstudiante(dto: EstudianteDto): Promise<EstudianteDto> {
    const r = await api.post<ResultadoOperacion<EstudianteDto>>("/estudiante", dto);
    if (!r.data.exito) throw new Error(r.data.mensaje);
    return r.data.datos;
}

export async function actualizarEstudiante(id: number, dto: EstudianteDto): Promise<EstudianteDto> {
    const r = await api.put<ResultadoOperacion<EstudianteDto>>(`/estudiante/${id}`, dto);
    if (!r.data.exito) throw new Error(r.data.mensaje);
    return r.data.datos;
}

export async function eliminarEstudiante(id: number): Promise<boolean> {
    const r = await api.delete<ResultadoOperacion<boolean>>(`/estudiante/${id}`);
    if (!r.data.exito) throw new Error(r.data.mensaje);
    return r.data.datos;
}