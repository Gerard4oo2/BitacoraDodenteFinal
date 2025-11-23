import { cursosFake } from "../../competencia/data/cursos.fake";
import { competenciasFake } from "../../competencia/data/competencia.fake";

export const getCompetenciasPorCurso = (cursoId: number) => {
    const curso = cursosFake.find(c => c.id === cursoId);
    if (!curso) return [];

    return competenciasFake.filter(c => c.areaId === curso.areaId);
};
