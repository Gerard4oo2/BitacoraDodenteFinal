import { useQuery } from "@tanstack/react-query";
import { obtenerAsistenciaActual } from "../api/asistencia.api";

export function useAsistencia(estudianteId: number) {
  return useQuery({
    queryKey: ["asistencia", estudianteId],
    queryFn: () => obtenerAsistenciaActual(estudianteId),
    enabled: !!estudianteId
  });
}
