import { useState } from "react";
import { competenciasFake } from "../data/competencia.fake";
import { capacidadesFake } from "../../capacidad/data/capacidades.fake";

// Definimos tipos para claridad
type Competencia = typeof competenciasFake[0];
type Capacidad = typeof capacidadesFake[0];
type ModalData = {
  competencia: Competencia;
  capacidades: Capacidad[];
}

// --- Iconos SVG (No requieren instalación) ---

const DotsIcon = () => (
  <svg xmlns="http://www.w3.org/2000/svg" fill="none" viewBox="0 0 24 24" strokeWidth={1.5} stroke="currentColor" className="w-5 h-5">
    <path strokeLinecap="round" strokeLinejoin="round" d="M12 6.75a.75.75 0 110-1.5.75.75 0 010 1.5zM12 12.75a.75.75 0 110-1.5.75.75 0 010 1.5zM12 18.75a.75.75 0 110-1.5.75.75 0 010 1.5z" />
  </svg>
);

const CloseIcon = () => (
  <svg xmlns="http://www.w3.org/2000/svg" fill="none" viewBox="0 0 24 24" strokeWidth={1.5} stroke="currentColor" className="w-6 h-6">
    <path strokeLinecap="round" strokeLinejoin="round" d="M6 18L18 6M6 6l12 12" />
  </svg>
);

// NUEVO: Ícono para la lista
const ListIcon = () => (
  <svg xmlns="http://www.w3.org/2000/svg" fill="none" viewBox="0 0 24 24" strokeWidth={1.5} stroke="currentColor" className="w-5 h-5 text-blue-500">
    <path strokeLinecap="round" strokeLinejoin="round" d="M8.25 6.75h7.5M8.25 12h7.5m-7.5 5.25h7.5M3.75 6.75h.007v.008H3.75V6.75zm.007 5.25h-.007v.008H3.75v-.008zm.007 5.25h-.007v.008H3.75v-.008z" />
  </svg>
);

// NUEVO: Ícono de check para cada item
const CheckIcon = () => (
  <svg xmlns="http://www.w3.org/2000/svg" fill="none" viewBox="0 0 24 24" strokeWidth={2.5} stroke="currentColor" className="w-4 h-4 text-green-500 shrink-0 mt-1">
    <path strokeLinecap="round" strokeLinejoin="round" d="M4.5 12.75l6 6 9-13.5" />
  </svg>
);

const getAreaEmoji = (areaNombre: string) => {
  const nombre = areaNombre.toLowerCase();
  if (nombre.includes("comunicacion")) return "🗣️";
  if (nombre.includes("matemática")) return "📊";
  if (nombre.includes("personal social")) return "👥";
  if (nombre.includes("ciencia y tecnologia")) return "🔬";
  if (nombre.includes("religiosa")) return "⛪";
  if (nombre.includes("arte y cultura")) return "🎨";
  if (nombre.includes("educación física")) return "🏃‍♂️";
  if (nombre.includes("inglés")) return "🇬🇧";
  return "📚";
};

// --- Componente Principal de la Página ---

export default function CompetenciaListPage() {
  const [modalData, setModalData] = useState<ModalData | null>(null);

  // Lógica para agrupar áreas (sin cambios)
  const areas = competenciasFake.reduce((acc, comp) => {
    const areaId = comp.areaId;
    if (!acc[areaId]) {
      acc[areaId] = {
        id: areaId,
        nombre: comp.areaCurricularDto.nombre,
        competencias: [],
      };
    }
    acc[areaId].competencias.push(comp);
    return acc;
  }, {} as Record<number, { id: number; nombre: string; competencias: Competencia[] }>);

  const listaDeAreas = Object.values(areas);

  const handleOpenModal = (competencia: Competencia) => {
    const capacidadesDeEstaCompetencia = capacidadesFake.filter(
      cap => cap.competenciaId === competencia.competenciaId
    );
    setModalData({
      competencia: competencia,
      capacidades: capacidadesDeEstaCompetencia,
    });
  };

  const handleCloseModal = () => {
    setModalData(null);
  };

  return (
    <div className="p-8 min-h-screen bg-slate-50 relative">
      <h1 className="text-4xl font-extrabold text-center mb-12 text-gray-800">
        Panel de Competencias por Curso
      </h1>

      <div className="grid md:grid-cols-2 gap-8 max-w-6xl mx-auto">
        {listaDeAreas.map(area => (
          <div
            key={area.id}
            className="bg-white shadow-xl rounded-2xl overflow-hidden border border-gray-100"
          >
            <div className="bg-linear-to-r from-blue-500 to-blue-600 p-6 flex items-center gap-4">
              <span className="text-3xl bg-white/20 p-2 rounded-lg">
                {getAreaEmoji(area.nombre)}
              </span>
              <h2 className="text-2xl font-bold text-white drop-shadow-sm">
                {area.nombre}
              </h2>
            </div>

            <div className="p-6 space-y-3">
              {area.competencias.map(comp => (
                <div
                  key={comp.competenciaId}
                  className="flex justify-between items-center bg-slate-50 
                             rounded-lg border border-slate-200 p-4"
                >
                  <span className="font-semibold text-blue-800 pr-10">
                    {comp.nombre}
                  </span>
                  <button
                    onClick={() => handleOpenModal(comp)}
                    className="text-gray-400 hover:text-gray-700 p-1 rounded-full 
                               hover:bg-slate-200 transition-all"
                  >
                    <DotsIcon />
                  </button>
                </div>
              ))}
            </div>
          </div>
        ))}
      </div>
      
      {/* EL COMPONENTE MODAL MEJORADO */}
   
      
      
      
      <ModalCapacidades data={modalData} onClose={handleCloseModal} />
    </div>
  );
}

// --- El Componente Modal (Ventana Bonita) ---

interface ModalProps {
  data: ModalData | null;
  onClose: () => void;
}

function ModalCapacidades({ data, onClose }: ModalProps) {
  if (!data) return null;

  return (
    // A. EL FONDO OSCURO (BACKDROP)
    <div
      onClick={onClose}
      className={`
        fixed inset-0 z-50 flex items-center justify-center p-4
        bg-black/60 backdrop-blur-sm /* Fondo más oscuro */
        
        transition-opacity duration-500 ease-in-out /* Transición más suave */
        
        ${data ? "opacity-100" : "opacity-0 pointer-events-none"}
      `}


 
      
    >
      {/* B. LA VENTANA (MODAL) */}
      <div
        onClick={e => e.stopPropagation()}
        className={`
          bg-white rounded-2xl shadow-2xl
          w-full max-w-2xl
          overflow-hidden /* Importante para los bordes redondeados */
          
          transition-all duration-500 ease-in-out /* Transición más suave */
          
          /* Animación de entrada: 'baja' suavemente */
          ${data ? "opacity-100 translate-y-0" : "opacity-0 -translate-y-10"}
        `}
      >
        {/* C. NUEVO ENCABEZADO DEL MODAL */}
        <div className="flex justify-between items-center p-6 bg-slate-50 border-b border-slate-200">
          <div>
            <h3 className="text-xs font-semibold text-blue-600 uppercase">
              Competencia
            </h3>
            <h2 className="text-xl font-bold text-gray-900 mt-1">
              {data.competencia.nombre}
            </h2>
          </div>
          <button
            onClick={onClose}
            className="text-gray-400 hover:text-gray-700
                       p-2 rounded-full hover:bg-gray-200 transition-all"
          >
            <CloseIcon />
          </button>
        </div>

        {/* D. CONTENIDO DEL MODAL (LISTA MEJORADA) */}
        <div className="p-8">
          <div className="flex items-center gap-2 mb-4">
            <ListIcon />
            <h4 className="text-lg font-bold text-gray-700">
              Capacidades
            </h4>
          </div>

          {/* Lista mejorada, sin bullet points feos */}
          <ul className="space-y-3 max-h-60 overflow-y-auto pr-2">
            {data.capacidades.length > 0 ? (
              data.capacidades.map(cap => (
                <li key={cap.capacidadId} className="flex items-start gap-3 p-4 bg-gray-50 rounded-lg border border-gray-200">
                  <CheckIcon />
                  <span className="text-gray-700">{cap.descripcion}</span>
                </li>
              ))
            ) : (
              <li className="italic text-gray-400">
                No hay capacidades registradas.
              </li>
            )}
          </ul>
        </div>

        {/* E. NUEVO PIE DE PÁGINA DEL MODAL */}
        <div className="flex justify-end p-4 bg-slate-50 border-t border-slate-200">
          <button
            onClick={onClose}
            className="px-6 py-2 bg-blue-600 text-white font-semibold rounded-lg shadow-md
                       hover:bg-blue-700 transition-all"
          >
            Cerrar
          </button>
        </div>
      </div>
    </div>
  );
}


