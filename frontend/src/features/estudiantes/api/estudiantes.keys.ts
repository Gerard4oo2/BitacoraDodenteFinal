export const estudiantesKeys = {
    all: ["estudiantes"] as const,
    list: () => [...estudiantesKeys.all, "list"] as const,
    detail: (id: number) => [...estudiantesKeys.all, "detail", id] as const,
};