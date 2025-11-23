import { useParams, Link } from "react-router-dom";
import { useEstudianteDetail } from "../hooks/useEstudiantes";

import Cargando from "../../../components/LoadingPage";
import Error from "../../../components/ErrorPage";

// Importamos tus componentes creados
import { DatosGenerales } from "../components/DatosGenerales";
import { NotasSection } from "../components/NotasSection";
import { AsistenciaSection } from "../components/AsistenciaSection";
import { ObservacionesSection } from "../components/ObservacionesSection";

export default function EstudiantePage() {
  const { id } = useParams();
  const estudianteId = Number(id);

  const { data, isLoading, error } = useEstudianteDetail(estudianteId);

  if (isLoading) return <Cargando message="Cargando datos del estudiante..." />;
  if (error) return <Error message={(error as Error).message} />;

  const est = data!;

  return (
    <div className="p-8 min-h-screen bg-slate-50">

      {/* ---------- ENCABEZADO ---------- */}
      <div className="flex justify-between items-center mb-6">
        <h1 className="text-3xl font-bold text-gray-900">
          Módulo del Estudiante
        </h1>

        <Link
          to="/estudiantes"
          className="px-4 py-2 bg-gray-700 text-white rounded-lg shadow hover:bg-gray-800"
        >
          ← Volver
        </Link>
      </div>

      {/* ---------- DISTRIBUCIÓN EN DOS COLUMNAS ---------- */}
      <div className="flex flex-col lg:flex-row gap-8">

        {/* ---------------- PANEL IZQUIERDO ---------------- */}
        <div className="w-full lg:w-1/3">
          <DatosGenerales data={est} />
        </div>

        {/* ---------------- PANEL DERECHO ---------------- */}
        <div className="w-full lg:w-2/3 space-y-8">

          {/* NOTAS */}
          <NotasSection estudianteId={estudianteId} />

          {/* ASISTENCIA */}
          <AsistenciaSection estudianteId={estudianteId} />

          {/* OBSERVACIONES */}
          <ObservacionesSection estudianteId={estudianteId} />

        </div>

      </div>
    </div>
  );
}
