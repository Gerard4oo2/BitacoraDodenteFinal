export const planificacionesKeys = {
    all: ["planificaciones"] as const,
    list: () => [...planificacionesKeys.all, "list"] as const,
    detail: (id: number) => [...planificacionesKeys.all, "detail", id] as const,
};