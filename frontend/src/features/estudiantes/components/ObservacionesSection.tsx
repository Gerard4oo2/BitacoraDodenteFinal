import { useEffect, useState } from "react";

export function ObservacionesSection({ estudianteId }: { estudianteId: number }) {
  const storageKey = `obs_${estudianteId}`;
  const [texto, setTexto] = useState("");
  const [lista, setLista] = useState<string[]>([]);

  useEffect(() => {
    const saved = localStorage.getItem(storageKey);
    if (saved) setLista(JSON.parse(saved));
  }, [estudianteId]);

  function guardar() {
    const nueva = [...lista, texto];
    setLista(nueva);
    localStorage.setItem(storageKey, JSON.stringify(nueva));
    setTexto("");
  }

  return (
    <div className="bg-white shadow-xl rounded-2xl p-6">
      <h2 className="text-2xl font-bold text-gray-900 mb-4">Observaciones</h2>

      <textarea
        className="w-full p-3 border rounded-lg"
        rows={4}
        placeholder="Escribe una observación..."
        value={texto}
        onChange={(e) => setTexto(e.target.value)}
      />

      <button
        onClick={guardar}
        className="mt-3 px-4 py-2 bg-blue-600 text-white rounded-lg hover:bg-blue-700"
      >
        Guardar
      </button>

      <ul className="mt-4 space-y-2">
        {lista.map((x, i) => (
          <li key={i} className="p-3 bg-slate-50 rounded-lg border">
            {x}
          </li>
        ))}
      </ul>
    </div>
  );
}
