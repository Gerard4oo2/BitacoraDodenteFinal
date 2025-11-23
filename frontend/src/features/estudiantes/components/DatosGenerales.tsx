import type { EstudianteDto } from "../../../types/estudiante";

export function DatosGenerales({ data }: { data: EstudianteDto }) {
  return (
    <div className="bg-white shadow-xl rounded-2xl p-6">

      <h2 className="text-2xl font-bold text-gray-900 mb-4">
        Datos Generales
      </h2>

      <div className="grid grid-cols-1 md:grid-cols-2 gap-4">

        <InfoItem label="Apellido Paterno" value={data.apellidoPaterno} />
        <InfoItem label="Apellido Materno" value={data.apellidoMaterno} />
        <InfoItem label="Nombre" value={data.nombre} />
        <InfoItem label="Documento" value={`${data.tipoDocumentoDto?.nombre} ${data.numeroDocumento}`} />

        <InfoItem label="Género" value={data.genero?.nombre || "No registrado"} />
        <InfoItem label="Fecha de nacimiento" value={data.fechaNacimiento} />

        <InfoItem label="Tutor" value={data.nombreTutor} />
        <InfoItem label="Teléfono tutor" value={data.telefonoTutor} />

        <InfoItem label="Estado" value={data.estaActivo ? "Activo" : "Inactivo"} />

      </div>
    </div>
  );
}

function InfoItem({ label, value }: { label: string; value: string }) {
  return (
    <div className="p-4 bg-slate-50 rounded-lg">
      <p className="text-sm font-medium text-gray-500">{label}</p>
      <p className="font-semibold text-gray-800">{value}</p>
    </div>
  );
}
