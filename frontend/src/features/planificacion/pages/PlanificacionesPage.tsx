import { Link } from "react-router-dom";
import { usePlanificacionesList, useEliminarPlanificacion } from "../hooks/usePlanificacion";
import Cargando from "../../../components/LoadingPage";
import Error from "../../../components/ErrorPage";
import { useState } from "react";
import { PlanificacionAccordionItem } from "../components/PlanificacionAccordionItem";

export default function PlanificacionesListPage() {
  // ✅ hooks SIEMPRE arriba, antes de cualquier return
  const { data, isLoading, error } = usePlanificacionesList();
  const eliminarPlanificacion = useEliminarPlanificacion();
  const [openId, setOpenId] = useState<number | null>(null);

  function toggle(id: number) {
    setOpenId(openId === id ? null : id);
  }

  if (isLoading) return <Cargando message="planificaciones" />;
  if (error) return <Error message={(error as Error).message} />;

  return (
    <div className="max-w-6xl mx-auto">
        <div className="flex justify-between mt-7 mb-5">
            <h1 className="font-serif text-3xl">Planificaciones Anuales</h1>

            <Link to="/estudiantes/nuevo" 
                className="bg-teal-600 hover:bg-teal-700 p-2 rounded-xl text-white duration-300 inline-flex">
                <span>
                    <svg xmlns="http://www.w3.org/2000/svg" fill="none" viewBox="0 0 24 24" stroke-width="1.5" stroke="currentColor" className="size-6">
                        <path stroke-linecap="round" stroke-linejoin="round" d="M12 4.5v15m7.5-7.5h-15" />
                    </svg>
                </span>
            </Link>
        </div>

        <hr className="text-gray-400" />

        <div className="grid grid-cols-1 md:grid-cols-2 gap-4 mt-6">
            {data?.map((p) => (
                <PlanificacionAccordionItem
                    key={p.planificacionId} p={p} isOpen={openId === p.planificacionId}
                    onToggle={toggle} onEliminarPlanificacion={(id) => eliminarPlanificacion.mutate(id)}
                />
            ))}
        </div>
    </div>
  );
}