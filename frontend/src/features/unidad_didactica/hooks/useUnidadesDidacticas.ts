import { useQuery, useMutation, useQueryClient } from "@tanstack/react-query";
import {
    listarUnidadesDidacticas,
    obtenerUnidadDidactica,
    crearUnidadDidactica,
    actualizarUnidadDidactica,
    eliminarUnidadDidactica,
} from "../api/unidadesDidacticas.api";

import { unidadesDidacticasKeys } from "../api/unidadesDidacticas.keys";
import type { UnidadDidacticaDto } from "../../../types/unidadDidactica";

export function useUnidadesDidacticasList(planificacionId: number) {
    return useQuery({
        queryKey: unidadesDidacticasKeys.list(planificacionId),
        queryFn: () => listarUnidadesDidacticas(planificacionId),
            enabled: planificacionId > 0,
    });
}

export function useUnidadDidacticaDetail(id: number) {
    return useQuery({
        queryKey: unidadesDidacticasKeys.detail(id),
        queryFn: () => obtenerUnidadDidactica(id), 
        enabled: !!id
    });
}

export function useCrearUnidadDidactica() {
    const qc = useQueryClient();
    return useMutation<UnidadDidacticaDto, Error, UnidadDidacticaDto>({
        mutationFn: (dto) => crearUnidadDidactica(dto),
        onSuccess: () => {
        qc.invalidateQueries({ queryKey: unidadesDidacticasKeys.all });
        },
    });
}

export function useActualizarUnidadDidactica(id: number) {
    const qc = useQueryClient();
    return useMutation<UnidadDidacticaDto, Error, UnidadDidacticaDto>({
        mutationFn: (dto) => actualizarUnidadDidactica(id, dto),
        onSuccess: () => {
        qc.invalidateQueries({ queryKey: unidadesDidacticasKeys.all });
        qc.invalidateQueries({ queryKey: unidadesDidacticasKeys.detail(id) });
        },
    });
}

export function useEliminarUnidadDidactica() {
    const qc = useQueryClient();
    return useMutation<boolean, Error, number>({
        mutationFn: (id) => eliminarUnidadDidactica(id),
        onSuccess: () => {
          qc.invalidateQueries({ queryKey: unidadesDidacticasKeys.all });
        },
    });
}