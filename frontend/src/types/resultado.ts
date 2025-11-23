export type ResultadoOperacion<T> = {
    exito: boolean;
    mensaje: string;
    datos: T;
};