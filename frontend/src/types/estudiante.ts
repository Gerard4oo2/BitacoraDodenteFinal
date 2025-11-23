import type { GeneralDto } from "./general";

export type EstudianteDto = {
  estudianteId: number;
  tipoDocumentoDto: GeneralDto | null;
  numeroDocumento: string;
  apellidoPaterno: string;
  apellidoMaterno: string;
  nombre: string;
  fechaNacimiento: string; // ISO string
  genero: GeneralDto | null;
  nombreTutor: string;
  telefonoTutor: string;
  estaActivo: boolean;
};