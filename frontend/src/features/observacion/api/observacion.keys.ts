export const observacionesKeys = {
    all: ["observaciones"] as const,
    list: () => [...observacionesKeys.all, "list"] as const,
    detail: (id: number) => [...observacionesKeys.all, "detail", id] as const,
};
