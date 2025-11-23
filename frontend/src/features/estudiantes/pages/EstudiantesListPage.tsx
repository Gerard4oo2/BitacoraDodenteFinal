import { Link } from "react-router-dom";
import { useEstudiantesList, useEliminarEstudiante } from "../hooks/useEstudiantes";
import Cargando from "../../../components/LoadingPage";
import Error from "../../../components/ErrorPage";

export function EstudiantesListPage() {
	const { data, isLoading, error } = useEstudiantesList();
	const eliminar = useEliminarEstudiante();

	if (isLoading) return <Cargando message="estudiantes"/>

	if (error) return <Error message={(error as Error).message} />

	return (
		<div style={{ padding: "1rem" }} className="max-w-6xl mx-auto">
			
			{/* ---------- TÍTULO Y BOTÓN NUEVO ESTUDIANTE ---------- */}
			<div className="flex justify-between mt-7 mb-5">
				<h1 className="font-serif text-3xl">Gestionar estudiantes</h1>
				
				<Link 
					to="/estudiantes/nuevo"
					className="bg-teal-600 hover:bg-teal-700 p-2 rounded-xl text-white duration-300 inline-flex"
				>
					<span>
						<svg 
							xmlns="http://www.w3.org/2000/svg" 
							fill="none" 
							viewBox="0 0 24 24" 
							strokeWidth="1.5" 
							stroke="currentColor" 
							className="size-6"
						>
							<path 
								strokeLinecap="round" 
								strokeLinejoin="round" 
								d="M12 4.5v15m7.5-7.5h-15" 
							/>
						</svg>
					</span>
				</Link>
			</div>

			<hr className="text-gray-400" />

			{/* ---------- TABLA DE ESTUDIANTES ---------- */}
			<div className="overflow-x-auto rounded-xl shadow-lg">
				<table 
					border={1} 
					cellPadding={5} 
					style={{ marginTop: "1rem" }} 
					className="min-w-full text-sm text-left text-gray-700"
				>
					<thead>
						<tr className="bg-medium-sea-green text-white">
							<th className="px-6 py-3 font-semibold">ID</th>
							<th className="px-6 py-3 font-semibold">Nombre completo</th>
							<th className="px-6 py-3 font-semibold">Documento</th>
							<th className="px-6 py-3 font-semibold">Género</th>
							<th className="px-6 py-3 font-semibold">Tutor</th>
							<th className="px-6 py-3 font-semibold">Activo</th>
							<th className="px-6 py-3"></th>
						</tr>
					</thead>

					<tbody>
						{data?.map((e) => (
							<tr 
								key={e.estudianteId} 
								className="border-b bg-teal-50 hover:bg-teal-100 transition duration-200"
							>
								{/* ID */}
								<td className="px-6 py-4">{e.estudianteId}</td>

								{/* ---------- NOMBRE CLICKEABLE QUE ABRE EL MÓDULO ---------- */}
								<td className="px-6 py-4">
									<Link 
										to={`/estudiantes/${e.estudianteId}`}
										className="text-blue-600 font-medium hover:underline"
									>
										{e.apellidoPaterno} {e.apellidoMaterno} {e.nombre}
									</Link>
								</td>

								{/* Documento */}
								<td className="px-6 py-4">
									{e.tipoDocumentoDto?.nombre} {e.numeroDocumento}
								</td>

								{/* Género */}
								<td className="px-6 py-4">{e.genero?.nombre}</td>

								{/* Tutor */}
								<td className="px-6 py-4">{e.nombreTutor}</td>

								{/* Activo */}
								<td className="px-6 py-4">{e.estaActivo ? "Sí" : "No"}</td>

								{/* ---------- BOTONES EDITAR Y ELIMINAR ---------- */}
								<td className="flex gap-2 px-6 py-4">

									{/* EDITAR */}
									<Link
										to={`/estudiantes/editar/${e.estudianteId}`}
										className="px-3 py-1 rounded-lg bg-amber-500 text-white hover:bg-amber-600 duration-300 flex items-center"
									>
										<svg 
											xmlns="http://www.w3.org/2000/svg" 
											viewBox="0 0 24 24" 
											fill="currentColor" 
											className="size-6"
										>
											<path d="M21.731 2.269a2.625 2.625 0 0 0-3.712 0l-1.157 1.157 3.712 3.712 1.157-1.157a2.625 2.625 0 0 0 0-3.712ZM19.513 8.199l-3.712-3.712-8.4 8.4a5.25 5.25 0 0 0-1.32 2.214l-.8 2.685a.75.75 0 0 0 .933.933l2.685-.8a5.25 5.25 0 0 0 2.214-1.32l8.4-8.4Z" />
											<path d="M5.25 5.25a3 3 0 0 0-3 3v10.5a3 3 0 0 0 3 3h10.5a3 3 0 0 0 3-3V13.5a.75.75 0 0 0-1.5 0v5.25a1.5 1.5 0 0 1-1.5 1.5H5.25a1.5 1.5 0 0 1-1.5-1.5V8.25a1.5 1.5 0 0 1 1.5-1.5h5.25a.75.75 0 0 0 0-1.5H5.25Z" />
										</svg>
									</Link>

									{/* ELIMINAR */}
									<button
										onClick={() => eliminar.mutate(e.estudianteId)}
										className="px-3 py-1 rounded-lg bg-red-500 text-white hover:bg-red-600 duration-300 flex items-center"
									>
										<svg 
											xmlns="http://www.w3.org/2000/svg" 
											viewBox="0 0 24 24" 
											fill="currentColor" 
											className="size-6"
										>
											<path 
												fillRule="evenodd" 
												d="M5.47 5.47a.75.75 0 0 1 1.06 0L12 10.94l5.47-5.47a.75.75 0 1 1 1.06 1.06L13.06 12l5.47 5.47a.75.75 0 1 1-1.06 1.06L12 13.06l-5.47 5.47a.75.75 0 0 1-1.06-1.06L10.94 12 5.47 6.53a.75.75 0 0 1 0-1.06Z" 
												clipRule="evenodd" 
											/>
										</svg>
									</button>

								</td>
							</tr>
						))}

						{/* SIN REGISTROS */}
						{data && data.length === 0 && (
							<tr>
								<td colSpan={7} className="text-center py-4">
									No hay estudiantes.
								</td>
							</tr>
						)}
					</tbody>
				</table>
			</div>
		</div>
	);
}
