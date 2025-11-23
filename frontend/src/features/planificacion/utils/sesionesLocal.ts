export const getSesiones = (planificacionId: string) => {
    const data = localStorage.getItem("sesiones");

    if (!data) return []; // ← siempre array

    const sesiones = JSON.parse(data);

    // Si esa planificación aún no tiene sesiones, devolver array vacío
    return Array.isArray(sesiones[planificacionId])
        ? sesiones[planificacionId]
        : [];
};

export const addSesion = (planificacionId: string, sesion: any) => {
    const data = localStorage.getItem("sesiones");
    let sesiones = data ? JSON.parse(data) : {};

    if (!Array.isArray(sesiones[planificacionId])) {
        sesiones[planificacionId] = [];
    }

    sesiones[planificacionId].push(sesion);

    localStorage.setItem("sesiones", JSON.stringify(sesiones));
};
