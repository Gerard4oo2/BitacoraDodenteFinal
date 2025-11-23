import { useQuery, useMutation, useQueryClient } from "@tanstack/react-query";
import {
  listarEstudiantes,
  obtenerEstudiante,
  crearEstudiante,
  actualizarEstudiante,
  eliminarEstudiante,
} from "../api/estudiantes.api";
import { estudiantesKeys } from "../api/estudiantes.keys";
import type { EstudianteDto } from "../../../types/estudiante";

export function useEstudiantesList() {
    return useQuery({
        queryKey: estudiantesKeys.list(),
        queryFn: listarEstudiantes, // devuelve EstudianteDto[]
    });
}

export function useEstudianteDetail(id: number) {
    return useQuery({
        queryKey: estudiantesKeys.detail(id),
        queryFn: () => obtenerEstudiante(id), // devuelve EstudianteDto
        enabled: !!id,
    });
}

export function useCrearEstudiante() {
    const qc = useQueryClient();
    return useMutation<EstudianteDto, Error, EstudianteDto>({
        mutationFn: (dto) => crearEstudiante(dto),
        onSuccess: () => {
        qc.invalidateQueries({ queryKey: estudiantesKeys.all });
        },
    });
}

export function useActualizarEstudiante(id: number) {
    const qc = useQueryClient();
    return useMutation<EstudianteDto, Error, EstudianteDto>({
        mutationFn: (dto) => actualizarEstudiante(id, dto),
        onSuccess: () => {
        qc.invalidateQueries({ queryKey: estudiantesKeys.all });
        qc.invalidateQueries({ queryKey: estudiantesKeys.detail(id) });
        },
    });
}

export function useEliminarEstudiante() {
    const qc = useQueryClient();
    return useMutation<boolean, Error, number>({
        mutationFn: (id) => eliminarEstudiante(id),
        onSuccess: () => {
          qc.invalidateQueries({ queryKey: estudiantesKeys.all });
        },
    });
}