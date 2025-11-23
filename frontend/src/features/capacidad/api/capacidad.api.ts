import { capacidadesFake } from "../data/capacidades.fake";

function sleep(ms: number) {
  return new Promise((resolve) => setTimeout(resolve, ms));
}

// 🔹 Obtener TODAS las capacidades
export async function listarCapacidades() {
  await sleep(200);
  return capacidadesFake;
}

// 🔹 Obtener capacidades por competenciaId
export async function listarCapacidadesPorCompetencia(competenciaId: number) {
  await sleep(150);
  return capacidadesFake.filter(c => c.competenciaId === competenciaId);
}

// 🔹 Obtener capacidades por área (usando competenciasFake)
import { competenciasFake } from "../../competencia/data/competencia.fake";

export async function listarCapacidadesPorArea(areaId: number) {
  await sleep(150);

  // Competencias asociadas al área
  const compsDelArea = competenciasFake
    .filter(c => c.areaId === areaId)
    .map(c => c.competenciaId);

  // Filtrar capacidades de esas competencias
  return capacidadesFake.filter(c => compsDelArea.includes(c.competenciaId));
}
