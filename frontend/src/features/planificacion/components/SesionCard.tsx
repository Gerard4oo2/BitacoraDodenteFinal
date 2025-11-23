import React from "react";
import { Link } from "react-router-dom";

interface UnidadCardProps {
    unidadId: number;
    titulo: string;
    descripcion?: string;
    sesionesCount: number;
}

export const UnidadCard: React.FC<UnidadCardProps> = ({
    unidadId,
    titulo,
    descripcion = "",
    sesionesCount
}) => {
    return (
        <div className="border rounded-xl p-4 shadow-md bg-white hover:shadow-lg transition-all">
            <h2 className="text-xl font-bold text-blue-800">{titulo}</h2>

            {descripcion && (
                <p className="text-gray-600 text-sm mt-1">{descripcion}</p>
            )}

            <p className="mt-2 text-sm text-gray-700">
                Sesiones creadas: <b>{sesionesCount}</b>
            </p>

            <div className="flex gap-3 mt-4">

                {/* ✔ Botón para crear nueva sesión */}
                <Link
                    to={`/planificacion/unidad/${unidadId}/crear-sesion`}
                    className="px-3 py-2 bg-green-600 text-white rounded-lg hover:bg-green-700"
                >
                    Crear Sesión
                </Link>

                {/* ✔ Botón para ver sesiones */}
                <Link
                    to={`/planificacion/unidad/${unidadId}/sesiones`}
                    className="px-3 py-2 bg-blue-600 text-white rounded-lg hover:bg-blue-700"
                >
                    Ver Sesiones
                </Link>
            </div>
        </div>
    );
};
