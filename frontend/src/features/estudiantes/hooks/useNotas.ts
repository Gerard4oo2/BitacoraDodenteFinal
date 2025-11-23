import { useQuery } from "@tanstack/react-query";
import { obtenerNotasAnuales } from "../api/notas.api";

export function useNotas(estudianteId: number) {
  return useQuery({
    queryKey: ["notas", estudianteId],
    queryFn: () => obtenerNotasAnuales(estudianteId),
    enabled: !!estudianteId
  });
}
