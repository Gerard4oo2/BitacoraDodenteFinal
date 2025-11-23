import { useState } from "react";
import { useNavigate, useParams } from "react-router-dom";
import { addSesion } from "../utils/sesionesLocal";
import { getCompetenciasPorCurso } from "../utils/getCompetenciasPorCurso";

export default function CrearSesionPage() {
    const { idPlanificacion } = useParams();
    const navigate = useNavigate();

    const cursoId = Number(idPlanificacion);
    const competencias = getCompetenciasPorCurso(cursoId);

    const [nombre, setNombre] = useState("");
    const [fecha, setFecha] = useState("");
    const [competenciaId, setCompetenciaId] = useState("");

    const handleCrear = () => {
        const competenciaSeleccionada = competencias.find(
            c => c.competenciaId === Number(competenciaId)
        );

        addSesion(idPlanificacion!, {
            nombre,
            fecha,
            competencia: competenciaSeleccionada?.nombre || ""
        });

        alert("Sesión creada con éxito");

        navigate(`/planificacion/${idPlanificacion}/sesiones`);
    };

    return (
        <div className="p-6">
            <h1 className="text-xl font-bold mb-4">Crear Sesión</h1>

            <label className="block mb-2">Nombre:</label>
            <input
                type="text"
                className="border p-2 rounded w-full mb-4"
                value={nombre}
                onChange={(e) => setNombre(e.target.value)}
            />

            <label className="block mb-2">Fecha:</label>
            <input
                type="date"
                className="border p-2 rounded w-full mb-4"
                value={fecha}
                onChange={(e) => setFecha(e.target.value)}
            />

            <label className="block mb-2">Competencia:</label>
            <select
                className="border p-2 rounded w-full mb-4"
                value={competenciaId}
                onChange={(e) => setCompetenciaId(e.target.value)}
            >
                <option value="">Seleccione competencia</option>

                {competencias.map(c => (
                    <option key={c.competenciaId} value={c.competenciaId}>
                        {c.nombre}
                    </option>
                ))}
            </select>

            <button
                onClick={handleCrear}
                className="bg-green-600 text-white px-4 py-2 rounded"
            >
                Guardar Sesión
            </button>
        </div>
    );
}
