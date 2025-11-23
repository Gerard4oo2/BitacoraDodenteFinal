export const competenciaKeys = {
    all: ["competencias"] as const,
    list: () => [...competenciaKeys.all, "list"] as const,
    detail: (id: number) => [...competenciaKeys.all, "detail", id] as const,
};
