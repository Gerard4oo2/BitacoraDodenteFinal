import { useQuery, useMutation, useQueryClient } from "@tanstack/react-query";
import {
    listarPlanificaciones,
    obtenerPlanificacion,
    crearPlanificacion,
    actualizarPlanificacion,
    eliminarPlanificacion,
} from "../api/planificaciones.api";

import { planificacionesKeys } from "../api/planificaciones.keys";
import type { PlanificacionDto } from "../../../types/planificacion";

export function usePlanificacionesList() {
    return useQuery({
        queryKey: planificacionesKeys.list(),
        queryFn: listarPlanificaciones
    });
}

export function usePlanificacionDetail(id: number) {
    return useQuery({
        queryKey: planificacionesKeys.detail(id),
        queryFn: () => obtenerPlanificacion(id), 
        enabled: !!id
    });
}

export function useCrearPlanificacion() {
    const qc = useQueryClient();
    return useMutation<PlanificacionDto, Error, PlanificacionDto>({
        mutationFn: (dto) => crearPlanificacion(dto),
        onSuccess: () => {
        qc.invalidateQueries({ queryKey: planificacionesKeys.all });
        },
    });
}

export function useActualizarPlanificacion(id: number) {
    const qc = useQueryClient();
    return useMutation<PlanificacionDto, Error, PlanificacionDto>({
        mutationFn: (dto) => actualizarPlanificacion(id, dto),
        onSuccess: () => {
        qc.invalidateQueries({ queryKey: planificacionesKeys.all });
        qc.invalidateQueries({ queryKey: planificacionesKeys.detail(id) });
        },
    });
}

export function useEliminarPlanificacion() {
    const qc = useQueryClient();
    return useMutation<boolean, Error, number>({
        mutationFn: (id) => eliminarPlanificacion(id),
        onSuccess: () => {
          qc.invalidateQueries({ queryKey: planificacionesKeys.all });
        },
    });
}