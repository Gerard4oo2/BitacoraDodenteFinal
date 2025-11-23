import { useNotas } from "../hooks/useNotas";

export function NotasSection({ estudianteId }: { estudianteId: number }) {
  const { data, isLoading, error } = useNotas(estudianteId);

  if (isLoading) return <p>Cargando notas...</p>;
  if (error) return <p>Error al cargar notas.</p>;

  const notas = data; // NotasAnualesDto del backend

  return (
    <div className="bg-white shadow-xl rounded-2xl p-6">
      <h2 className="text-2xl font-bold text-gray-900 mb-4">Notas Anuales</h2>

      <div className="grid grid-cols-1 md:grid-cols-4 gap-4">
        <NoteItem label="Bimestre 1" value={notas.bimestre1} />
        <NoteItem label="Bimestre 2" value={notas.bimestre2} />
        <NoteItem label="Bimestre 3" value={notas.bimestre3} />
        <NoteItem label="Bimestre 4" value={notas.bimestre4} />
      </div>

    </div>
  );
}

function NoteItem({ label, value }: { label: string; value: number }) {
  return (
    <div className="p-4 bg-slate-50 rounded-lg text-center">
      <p className="text-gray-500">{label}</p>
      <p className="text-3xl font-bold text-blue-600">{value ?? "-"}</p>
    </div>
  );
}
