//export default function EstudiantePanelPage() {


import React, { useState } from "react";

// --- DATOS FALSOS (MOCK DATA) PARA LAS NOTAS ---
// Datos para los 7 cursos con notas bimestrales (A, B, C)
const fakeGradesData = [
  {
    curso: "Comunicacion",
    b1: "A", b2: "B", b3: "A", b4: "A", final: "A",
  },
  {
    curso: "Matematicas",
    b1: "B", b2: "A", b3: "B", b4: "B", final: "B",
  },
  {
    curso: "Personal Social",
    b1: "A", b2: "A", b3: "A", b4: "A", final: "A",
  },
  {
    curso: "Ciencia y Tecnologia",
    b1: "B", b2: "B", b3: "A", b4: "B", final: "B",
  },
  {
    curso: "Educacion Religiosa",
    b1: "A", b2: "A", b3: "A", b4: "A", final: "A",
  },
  {
    curso: "Arte y Cultura",
    b1: "A", b2: "B", b3: "A", b4: "A", final: "A",
  },

];

// --- Helper para dar color a las notas ---
const getGradeColor = (grade: string) => {
  if (grade === "A") return "bg-green-100 text-green-800 font-bold";
  if (grade === "B") return "bg-blue-100 text-blue-800 font-medium";
  if (grade === "C") return "bg-red-100 text-red-800 font-medium";
  return "bg-gray-100 text-gray-800";
};

export default function EstudiantePanelPage() {

  // Estado para controlar la pestaña activa (calificaciones o asistencia)
  const [activeTab, setActiveTab] = useState("calificaciones");

  return (
    <div className="p-8 min-h-screen bg-slate-50">
      <h1 className="text-3xl font-bold mb-6 text-gray-900">
        Panel del Estudiante
      </h1>

      <div className="flex flex-col lg:flex-row gap-8">
        {/* ----- PANEL IZQUIERDO (PERFIL) ----- */}
        <div className="w-full lg:w-1/3 bg-white shadow-xl rounded-2xl p-6 h-fit">
          <div className="flex flex-col items-center text-center">
            <div
              className="w-24 h-24 rounded-full bg-gradient-to-br from-blue-500 to-blue-700 
                         flex items-center justify-center text-white text-4xl font-bold
                         ring-4 ring-white shadow-md"
            >
              ME
            </div>

            <h2 className="mt-4 text-xl font-bold text-gray-900">
              Maria Elena Rodriguez Garcia
            </h2>
            <p className="text-gray-500 text-sm">ID: 72849561</p>
          </div>

          <div className="mt-8 space-y-4">
            {/* --- MÁS INFORMACIÓN PERSONAL --- */}
            <div className="p-4 bg-slate-50 rounded-lg">
              <p className="text-sm font-medium text-gray-500">
                Grado y Seccion
              </p>
              <p className="font-semibold text-gray-800">5to Grado "B"</p>
            </div>
            <div className="p-4 bg-slate-50 rounded-lg">
              <p className="text-sm font-medium text-gray-500">
                Fecha de Nacimiento
              </p>
              <p className="font-semibold text-gray-800">15 de Marzo, 2012</p>
            </div>
            <div className="p-4 bg-slate-50 rounded-lg">
              <p className="text-sm font-medium text-gray-500">DNI</p>
              <p className="font-semibold text-gray-800">72849561</p>
            </div>
            <div className="p-4 bg-slate-50 rounded-lg">
              <p className="text-sm font-medium text-gray-500">Apoderado</p>
              <p className="font-semibold text-gray-800">
                Carlos Rodriguez Martinez
              </p>
            </div>
            <div className="p-4 bg-slate-50 rounded-lg">
              <p className="text-sm font-medium text-gray-500">
                Telefono de Emergencia
              </p>
              <p className="font-semibold text-gray-800">+51 987 654 321</p>
            </div>
          </div>
        </div>

        {/* ----- PANEL DERECHO (CONTENIDO CON PESTAÑAS) ----- */}
        <div className="w-full lg:w-2/3">
          {/* --- NAVEGACIÓN DE PESTAÑAS --- */}
          <div className="flex gap-2 mb-6">
            <button
              onClick={() => setActiveTab("calificaciones")}
              className={`px-6 py-3 font-semibold rounded-t-lg transition-all 
                ${activeTab === "calificaciones"
                  ? "bg-white text-blue-600 shadow-lg"
                  : "bg-gray-200 text-gray-600 hover:bg-gray-300"
                }`}
            >
              Calificaciones
            </button>
            <button
              onClick={() => setActiveTab("asistencia")}
              className={`px-6 py-3 font-semibold rounded-t-lg transition-all 
                ${activeTab === "asistencia"
                  ? "bg-white text-blue-600 shadow-lg"
                  : "bg-gray-200 text-gray-600 hover:bg-gray-300"
                }`}
            >
              Asistencia
            </button>
          </div>

          {/* --- CONTENIDO DE PESTAÑAS --- */}

          {/* === PESTAÑA CALIFICACIONES === */}
          {activeTab === "calificaciones" && (
            <div className="bg-white shadow-xl rounded-2xl rounded-tr-none p-8">
              <h2 className="text-2xl font-bold text-gray-900 mb-6">
                Reporte de Calificaciones Bimestrales
              </h2>

              {/* Tabla de Notas */}
              <div className="overflow-x-auto rounded-lg shadow-md border border-gray-200">
                <table className="w-full min-w-max">
                  <thead className="bg-slate-50 border-b border-gray-200">
                    <tr>
                      <th className="px-6 py-4 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">
                        Curso
                      </th>
                      <th className="px-4 py-4 text-center text-xs font-medium text-gray-500 uppercase tracking-wider">
                        B1
                      </th>
                      <th className="px-4 py-4 text-center text-xs font-medium text-gray-500 uppercase tracking-wider">
                        B2
                      </th>
                      <th className="px-4 py-4 text-center text-xs font-medium text-gray-500 uppercase tracking-wider">
                        B3
                      </th>
                      <th className="px-4 py-4 text-center text-xs font-medium text-gray-500 uppercase tracking-wider">
                        B4
                      </th>
                      <th className="px-6 py-4 text-center text-xs font-medium text-gray-500 uppercase tracking-wider">
                        Promedio
                      </th>
                    </tr>
                  </thead>
                  <tbody className="bg-white divide-y divide-gray-200">
                    {fakeGradesData.map((data) => (
                      <tr key={data.curso} className="hover:bg-gray-50">
                        <td className="px-6 py-4 font-medium text-gray-900">
                          {data.curso}
                        </td>
                        <td className="px-4 py-4 text-center">
                          <span
                            className={`px-3 py-1 rounded-full text-sm ${getGradeColor(
                              data.b1
                            )}`}
                          >
                            {data.b1}
                          </span>
                        </td>
                        <td className="px-4 py-4 text-center">
                          <span
                            className={`px-3 py-1 rounded-full text-sm ${getGradeColor(
                              data.b2
                            )}`}
                          >
                            {data.b2}
                          </span>
                        </td>
                        <td className="px-4 py-4 text-center">
                          <span
                            className={`px-3 py-1 rounded-full text-sm ${getGradeColor(
                              data.b3
                            )}`}
                          >
                            {data.b3}
                          </span>
                        </td>
                        <td className="px-4 py-4 text-center">
                          <span
                            className={`px-3 py-1 rounded-full text-sm ${getGradeColor(
                              data.b4
                            )}`}
                          >
                            {data.b4}
                          </span>
                        </td>
                        <td className="px-6 py-4 text-center">
                          <span
                            className={`px-3 py-1 rounded-full text-sm ${getGradeColor(
                              data.final
                            )}`}
                          >
                            {data.final}
                          </span>
                        </td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              </div>
            </div>
          )}

          {/* === PESTAÑA ASISTENCIA === */}
          {activeTab === "asistencia" && (
            <div className="bg-white shadow-xl rounded-2xl rounded-tr-none p-8">
              <h2 className="text-2xl font-bold text-gray-900 mb-6">
                Reporte de Asistencia
              </h2>

              <div className="flex justify-between items-end mb-2">
                <p className="text-sm font-medium text-gray-600">
                  Porcentaje de Asistencia
                </p>
                <p className="text-lg font-bold text-emerald-600">
                  91.7% (Excelente)
                </p>
              </div>
              <div className="w-full h-4 bg-slate-200 rounded-full overflow-hidden">
                <div
                  className="h-4 bg-emerald-600 rounded-full"
                  style={{ width: "91.7%" }}
                ></div>
              </div>

              <div className="grid grid-cols-1 md:grid-cols-3 gap-6 mt-8">
                <div className="bg-green-100 p-6 rounded-xl shadow-md border border-green-200 text-center">
                  <h3 className="text-4xl font-extrabold text-green-700">
                    165
                  </h3>
                  <p className="text-sm font-medium text-green-800 mt-1">
                    Asistencias
                  </p>
                </div>
                <div className="bg-red-100 p-6 rounded-xl shadow-md border border-red-200 text-center">
                  <h3 className="text-4xl font-extrabold text-red-700">8</h3>
                  <p className="text-sm font-medium text-red-800 mt-1">
                    Faltas
                  </p>
                </div>
                <div className="bg-yellow-100 p-6 rounded-xl shadow-md border border-yellow-200 text-center">
                  <h3 className="text-4xl font-extrabold text-yellow-700">
                    7
                  </h3>
                  <p className="text-sm font-medium text-yellow-800 mt-1">
                    Tardanzas
                  </p>
                </div>
              </div>

              <p className="text-sm text-gray-500 text-right mt-6">
                Total de días evaluados: 180
              </p>
            </div>
          )}
        </div>
      </div>
    </div>
  );
}