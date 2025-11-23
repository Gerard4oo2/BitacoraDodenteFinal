import { useState } from "react";
import { competenciasFake } from "../../competencia/data/competencia.fake";
import { capacidadesFake } from "../data/capacidades.fake";

export default function CapacidadListPage() {

    // Cursos permitidos (excluir inglés y educación física)
    const cursos = competenciasFake
        .map(c => ({ id: c.areaId, nombre: c.areaCurricularDto.nombre }))
        .filter((v, i, self) =>
            i === self.findIndex(x => x.id === v.id) // único por área
        )
        .filter(c => c.nombre !== "Inglés" && c.nombre !== "Educación Física");

    const [areaSeleccionada, setAreaSeleccionada] = useState<number | null>(null);

    // Competencias del área seleccionada
    const competenciasArea =
        areaSeleccionada === null
            ? []
            : competenciasFake.filter(c => c.areaId === areaSeleccionada);

    // Capacidades asociadas
    const capacidades = capacidadesFake.filter(cap =>
        competenciasArea.some(comp => comp.competenciaId === cap.competenciaId)
    );
    
    // Obtenemos el nombre del área seleccionada para el título
    const nombreAreaSeleccionada = 
        cursos.find(c => c.id === areaSeleccionada)?.nombre || "";

    return (
        // 1. MEJORA: Fondo de página gris claro y más espaciado general (padding)
        <div className="flex gap-8 p-8 min-h-screen bg-gray-50">

            {/* ----------------- BOTONES DE CURSOS ----------------- */}
            {/* 2. MEJORA: Tarjeta blanca definida, ancho fijo y con sombra */}
            <div className="w-1/3 max-w-xs bg-white p-6 rounded-xl shadow-lg h-fit">
                <h2 className="text-2xl font-semibold text-gray-800 mb-5">
                    Capacidades por curso
                </h2>

                <div className="flex flex-col gap-2">
                    {cursos.map((c) => (
                        <button
                            key={c.id}
                            // 3. MEJORA: Botones más limpios, sin bordes, mejor estado activo
                            className={`w-full px-4 py-3 rounded-lg text-left font-medium transition-all duration-200
                            ${areaSeleccionada === c.id
                                ? "bg-blue-600 text-white shadow-md" // Activo: Azul, con sombra
                                : "text-gray-700 hover:bg-gray-100 hover:text-blue-700" // Inactivo: Gris, hover sutil
                            }`}
                            onClick={() => setAreaSeleccionada(c.id)}
                        >
                            {c.nombre}
                        </button>
                    ))}
                </div>
            </div>

            {/* ----------------- TABLA ----------------- */}
            {/* 4. MEJORA: La sección de la tabla ahora también es una tarjeta definida */}
            <div className="w-2/3 bg-white p-8 rounded-xl shadow-lg">
                <h2 className="text-3xl font-bold text-gray-800 mb-6">
                    {areaSeleccionada ? nombreAreaSeleccionada : "Seleccione un curso"}
                </h2>

                {/* 5. MEJORA: Estado vacío (placeholder) más amigable */}
                {!areaSeleccionada && (
                    <div className="p-8 text-center bg-blue-50 rounded-lg border-2 border-dashed border-blue-200">
                        <p className="text-lg font-medium text-blue-700">
                            👈 Por favor, elija un curso de la lista
                        </p>
                        <p className="text-gray-500 mt-1">
                            Aquí se mostrarán las competencias y capacidades asociadas.
                        </p>
                    </div>
                )}

                {areaSeleccionada && (
                    // 6. MEJORA: Contenedor para que la sombra y bordes redondeados rodeen la tabla
                    <div className="rounded-lg shadow-md overflow-hidden border border-gray-700">
                        <table className="w-full">
                            {/* 7. MEJORA: Encabezado más limpio (color sutil, mayúsculas) */}
                            <thead className="bg-slate-50 border-b border-gray-200">
                                <tr>
                                    <th className="px-6 py-4 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">
                                        Competencia
                                    </th>
                                    <th className="px-6 py-4 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">
                                        Capacidad
                                    </th>
                                </tr>
                            </thead>

                            {/* 8. MEJORA: Líneas de división solo horizontales (más limpio) */}
                            <tbody className="bg-white divide-y divide-gray-400">
                                {competenciasArea.map((comp) => {
                                    const caps = capacidades.filter(
                                        c => c.competenciaId === comp.competenciaId
                                    );

                                    return caps.map((cap, i) => (
                                        // 9. MEJORA: Transición suave al pasar el mouse
                                        <tr key={cap.capacidadId} className="hover:bg-gray-50 transition-colors">
                                            {i === 0 && (
                                                // 10. MEJORA: Mejor espaciado, color de fondo sutil, alineado arriba
                                                <td
                                                    className="px-6 py-4 align-top font-medium text-gray-900 bg-gray-50 w-1/3"
                                                    rowSpan={caps.length}
                                                >
                                                    {comp.nombre}
                                                </td>
                                            )}
                                            {/* 11. MEJORA: Mejor espaciado, alineado arriba */}
                                            <td className="px-6 py-4 align-top text-sm text-gray-700">
                                                {cap.descripcion}
                                            </td>
                                        </tr>
                                    ));
                                })}
                            </tbody>
                        </table>
                    </div>
                )}
            </div>
        </div>
    );
}