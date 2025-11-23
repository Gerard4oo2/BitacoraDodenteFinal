
import React from "react";
import { useNavigate, useParams } from "react-router-dom";
import { getSesiones } from "../utils/sesionesLocal";

export default function SesionesPage() {
    const { idPlanificacion } = useParams();
    const navigate = useNavigate();

    const sesiones = getSesiones(idPlanificacion!);

    return (
        <div className="p-6">
            <h1 className="text-xl font-bold mb-4">
                Sesiones — Planificación {idPlanificacion}
            </h1>

            <button
                onClick={() =>
                    navigate(`/planificacion/${idPlanificacion}/crear-sesion`)
                }
                className="bg-blue-600 text-white px-4 py-2 rounded mb-4"
            >
                + Crear Sesión
            </button>






            <div>
                {sesiones.length === 0 ? (
                    <p className="text-gray-500">Aún no hay sesiones creadas.</p>
                ) : (
                    sesiones.map((s, i) => (
                        <div key={i} className="border rounded p-3 mb-2">
                            <h3 className="font-bold">{s.nombre}</h3>
                            <p>Fecha: {s.fecha}</p>
                            <p>Competencia: {s.competencia}</p>
                        </div>
                    ))
                )}
            </div>
        </div>
    );
}
