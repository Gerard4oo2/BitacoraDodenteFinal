import { Link } from "react-router-dom";
import { useUnidadesDidacticasList, useEliminarUnidadDidactica } from "../../unidad_didactica/hooks/useUnidadesDidacticas";
import type { PlanificacionDto } from "../../../types/planificacion";

type Props = {
    p: PlanificacionDto;
    isOpen: boolean;
    onToggle: (id: number) => void;
    onEliminarPlanificacion: (id: number) => void;
};

export function PlanificacionAccordionItem({ p, isOpen, onToggle, onEliminarPlanificacion }: Props) {
    const { data: unidades, isLoading } = useUnidadesDidacticasList(
        isOpen ? p.planificacionId : 0
    );

    const eliminarUnidadDidactica = useEliminarUnidadDidactica();

    return (
        <div className="rounded-2xl border border-emerald-700 bg-emerald-50 shadow-sm">
        {/* HEADER */}
        <button className="w-full p-4 rounded-xl shadow bg-emerald-50 cursor-pointer border-emerald-600 border-3 
        hover:bg-green-100 flex items-center justify-between" onClick={() => onToggle(p.planificacionId)} type="button">
            <div>
                <p className="text-lg font-bold">{p.areaCurricular?.nombre}</p>
                <p className="text-sm text-gray-600">{p.anioEscolar}</p>
            </div>

            <div className="flex items-center gap-2">
                <div>
                    <Link to={`/planificaciones/${p.planificacionId}`} onClick={(e) => e.stopPropagation()}
                    className="px-3 py-1 rounded-lg bg-amber-500 text-white hover:bg-amber-600 inline-flex duration-300">
                        <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 24 24" fill="currentColor" className="size-6">
                            <path d="M21.731 2.269a2.625 2.625 0 0 0-3.712 0l-1.157 1.157 3.712 3.712 1.157-1.157a2.625 2.625 0 0 0 0-3.712ZM19.513 8.199l-3.712-3.712-8.4 8.4a5.25 5.25 0 0 0-1.32 2.214l-.8 2.685a.75.75 0 0 0 .933.933l2.685-.8a5.25 5.25 0 0 0 2.214-1.32l8.4-8.4Z" />
                            <path d="M5.25 5.25a3 3 0 0 0-3 3v10.5a3 3 0 0 0 3 3h10.5a3 3 0 0 0 3-3V13.5a.75.75 0 0 0-1.5 0v5.25a1.5 1.5 0 0 1-1.5 1.5H5.25a1.5 1.5 0 0 1-1.5-1.5V8.25a1.5 1.5 0 0 1 1.5-1.5h5.25a.75.75 0 0 0 0-1.5H5.25Z" />
                        </svg>
                    </Link> {" "}

                    <button onClick={(e) => { e.stopPropagation(); onEliminarPlanificacion(p.planificacionId); }} type="button"
                        className="px-3 py-1 rounded-lg bg-red-500 text-white hover:bg-red-600 inline-flex duration-300">
                        <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 24 24" fill="currentColor" className="size-6">
                            <path fill-rule="evenodd" d="M5.47 5.47a.75.75 0 0 1 1.06 0L12 10.94l5.47-5.47a.75.75 0 1 1 1.06 1.06L13.06 12l5.47 5.47a.75.75 0 1 1-1.06 1.06L12 13.06l-5.47 5.47a.75.75 0 0 1-1.06-1.06L10.94 12 5.47 6.53a.75.75 0 0 1 0-1.06Z" clip-rule="evenodd" />
                        </svg>
                    </button>
                </div>

                <div className={`transition-transform duration-300 ${ isOpen ? "rotate-180" : "" }`}> ▼ </div>
            </div>
        </button>

        {/* BODY */}
        {isOpen && (
            <div className="px-5 pb-4 animate-fadeIn">
            {isLoading && (
                <p className="text-sm text-gray-500">Cargando unidades...</p>
            )}

            {!isLoading && (!unidades || unidades.length === 0) && (
                <p className="text-sm text-gray-500">
                No hay unidades didácticas registradas.
                </p>
            )}

            {!isLoading && unidades && unidades.length > 0 && (
                <ul className="space-y-3">
                {unidades.map((u) => (
                    <li
                    key={u.unidadDidacticaId}
                    className="flex justify-between items-center bg-white rounded-xl border px-4 py-3 shadow-sm"
                    >
                    <div>
                        <p className="font-medium text-gray-800">{u.titulo}</p>
                    </div>

                    <div className="flex gap-2">
                        <Link
                        className="px-3 py-1 rounded-full text-xs border border-yellow-600 text-yellow-600 hover:bg-yellow-50 transition"
                        to={`/unidades-didacticas/${u.unidadDidacticaId}`}
                        >
                        Editar
                        </Link>

                        <button
                        className="px-3 py-1 rounded-full text-xs border border-red-600 text-red-600 hover:bg-red-50 transition"
                        onClick={() =>
                            eliminarUnidadDidactica.mutate(u.unidadDidacticaId)
                        }
                        type="button"
                        >
                        Eliminar
                        </button>
                    </div>
                    </li>
                ))}
                </ul>
            )}
            </div>
        )}
        </div>
    );
}