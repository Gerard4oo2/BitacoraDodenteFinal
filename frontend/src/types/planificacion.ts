import type { GeneralDto } from "./general";

export type PlanificacionDto = {
    planificacionId: number,
    areaCurricularId: number,
    areaCurricular: GeneralDto | null;
    anioEscolar: number,
}