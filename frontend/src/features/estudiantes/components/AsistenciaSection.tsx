import { useAsistencia } from "../hooks/useAsistencia";

export function AsistenciaSection({ estudianteId }: { estudianteId: number }) {
  const { data, isLoading, error } = useAsistencia(estudianteId);

  if (isLoading) return <p>Cargando asistencia...</p>;
  if (error) return <p>Error al cargar asistencia.</p>;

  const a = data; // AsistenciaResumenDto

  return (
    <div className="bg-white shadow-xl rounded-2xl p-6">

      <h2 className="text-2xl font-bold text-gray-900 mb-4">Asistencia</h2>

      <div className="grid grid-cols-1 md:grid-cols-3 gap-4">

        <AsistenciaItem label="Asistencias" value={a.asistencias} color="green" />
        <AsistenciaItem label="Faltas" value={a.faltas} color="red" />
        <AsistenciaItem label="Tardanzas" value={a.tardanzas ?? 0} color="yellow" />

      </div>

      <p className="text-gray-500 text-right mt-4">
        Días evaluados: {a.totalDias || 0}
      </p>
    </div>
  );
}

function AsistenciaItem({
  label,
  value,
  color,
}: {
  label: string;
  value: number;
  color: string;
}) {
  const colors: any = {
    green: "bg-green-100 text-green-700",
    red: "bg-red-100 text-red-700",
    yellow: "bg-yellow-100 text-yellow-700",
  };

  return (
    <div className={`${colors[color]} p-6 rounded-xl shadow text-center`}>
      <h3 className="text-4xl font-extrabold">{value}</h3>
      <p className="text-sm font-medium mt-1">{label}</p>
    </div>
  );
}
