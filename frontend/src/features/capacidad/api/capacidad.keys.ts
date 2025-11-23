export const capacidadKeys = {
    listar: ["capacidades"] as const,
    porArea: (areaId: number) => ["capacidades", "area", areaId] as const,
    porCompetencia: (competenciaId: number) =>
        ["capacidades", "competencia", competenciaId] as const
};
