import { useEffect, useState } from "react";
import { listarCapacidades, listarCapacidadesPorArea } from "../api/capacidad.api";
import type { CapacidadDto } from "../../../types/capacidad";

export function useCapacidades() {
    const [capacidades, setCapacidades] = useState<CapacidadDto[]>([]);

    useEffect(() => {
        listarCapacidades().then(setCapacidades);
    }, []);

    return { capacidades };
}

export function useCapacidadesPorArea(areaId: number) {
    const [capacidades, setCapacidades] = useState<CapacidadDto[]>([]);

    useEffect(() => {
        listarCapacidadesPorArea(areaId).then(setCapacidades);
    }, [areaId]);

    return { capacidades };
}
