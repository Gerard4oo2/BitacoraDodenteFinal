import { useQuery, useMutation, useQueryClient } from "@tanstack/react-query";
import {
  listarObservaciones,
  obtenerObservacion,
  crearObservacion,
  actualizarObservacion,
  eliminarObservacion,
} from "../api/observaciones.api";
import { observacionesKeys } from "../api/observaciones.keys";
import type { ObservacionDto } from "../../../types/observacion";

export function useObservacionesList() {
  return useQuery({
    queryKey: observacionesKeys.list(),
    queryFn: listarObservaciones, // devuelve ObservacionDto[]
  });
}

export function useObservacionDetail(id: number) {
  return useQuery({
    queryKey: observacionesKeys.detail(id),
    queryFn: () => obtenerObservacion(id), // devuelve ObservacionDto
    enabled: !!id,
  });
}

export function useCrearObservacion() {
  const qc = useQueryClient();
  return useMutation<ObservacionDto, Error, ObservacionDto>({
    mutationFn: (dto) => crearObservacion(dto),
    onSuccess: () => {
      qc.invalidateQueries({ queryKey: observacionesKeys.all });
    },
  });
}

export function useActualizarObservacion(id: number) {
  const qc = useQueryClient();
  return useMutation<ObservacionDto, Error, ObservacionDto>({
    mutationFn: (dto) => actualizarObservacion(id, dto),
    onSuccess: () => {
      qc.invalidateQueries({ queryKey: observacionesKeys.all });
      qc.invalidateQueries({ queryKey: observacionesKeys.detail(id) });
    },
  });
}

export function useEliminarObservacion() {
  const qc = useQueryClient();
  return useMutation<boolean, Error, number>({
    mutationFn: (id) => eliminarObservacion(id),
    onSuccess: () => {
      qc.invalidateQueries({ queryKey: observacionesKeys.all });
    },
  });
}
