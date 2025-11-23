import type { GeneralDto } from "../types/general";

export const TIPOS_DOCUMENTO: GeneralDto[] = [
  { id: 1, nombre: "DNI" },
  { id: 2, nombre: "Pasaporte" },
  { id: 3, nombre: "Carné de extranjería" },
];

export const GENEROS: GeneralDto[] = [
  { id: 1, nombre: "Masculino" },
  { id: 2, nombre: "Femenino" },
];