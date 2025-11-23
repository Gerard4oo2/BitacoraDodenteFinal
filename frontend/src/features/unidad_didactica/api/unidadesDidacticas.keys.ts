export const unidadesDidacticasKeys = {
    all: ["unidadesDidacticas"] as const,
    list: (planificacionId: number) => [...unidadesDidacticasKeys.all, "list", planificacionId] as const,
    detail: (id: number) => [...unidadesDidacticasKeys.all, "detail", id] as const,
};
