// src/features/estudiantes/pages/EstudianteEditPage.tsx
import { useParams, Link, useNavigate } from "react-router-dom";
import { useEstudianteDetail, useActualizarEstudiante } from "../hooks/useEstudiantes";
import { useForm } from "react-hook-form";
import { useEffect } from "react";
import type { EstudianteDto } from "../../../types/estudiante";
import { TIPOS_DOCUMENTO, GENEROS } from "../../../data/catalogos";
import { FormSelect } from "../../../components/form/FormSelect";
import { FormTextInput } from "../../../components/form/FormTextInput";
import type { EstudianteFormValues } from "../types/EstudianteFromValues";
import Cargando from "../../../components/LoadingPage";
import Error from "../../../components/ErrorPage";

export function EstudianteEditPage() {
	const { id } = useParams();
	const estudianteId = Number(id);

	const { data, isLoading, error } = useEstudianteDetail(estudianteId);
	const { mutateAsync, error: mutationError } = useActualizarEstudiante(estudianteId);
	const nav = useNavigate();

	const { register, handleSubmit, reset, formState: { errors } } = useForm<EstudianteFormValues>();

	useEffect(() => {
		if (data) {
			const fecha = data.fechaNacimiento
				? new Date(data.fechaNacimiento).toISOString().split("T")[0]
				: new Date().toISOString().split("T")[0];

			reset({
				tipoDocumentoId: data.tipoDocumentoDto
				? String(data.tipoDocumentoDto.id)
				: "",
				generoId: data.genero ? String(data.genero.id) : "",
				numeroDocumento: data.numeroDocumento,
				apellidoPaterno: data.apellidoPaterno,
				apellidoMaterno: data.apellidoMaterno,
				nombre: data.nombre,
				fechaNacimiento: fecha,
				nombreTutor: data.nombreTutor,
				telefonoTutor: data.telefonoTutor,
				estaActivo: data.estaActivo,
			});
		}
	}, [data, reset]);

	if (isLoading) return <Cargando message="estudiante"/>
	if (error) return <Error message={(error as Error).message} />
	if (!data) return <Error message="No se encontró al estudiante." />

	async function onSubmit(values: EstudianteFormValues) {
		if (!data) return;

		const tipoDoc = TIPOS_DOCUMENTO.find(
			(t) => t.id === Number(values.tipoDocumentoId)
		) ?? null;

		const genero = GENEROS.find(
			(g) => g.id === Number(values.generoId)
		) ?? null;

		const dto: EstudianteDto = {
			estudianteId,
			tipoDocumentoDto: tipoDoc,
			genero,
			numeroDocumento: values.numeroDocumento,
			apellidoPaterno: values.apellidoPaterno,
			apellidoMaterno: values.apellidoMaterno,
			nombre: values.nombre,
			fechaNacimiento: values.fechaNacimiento,
			nombreTutor: values.nombreTutor,
			telefonoTutor: values.telefonoTutor,
			estaActivo: values.estaActivo,
		};

		await mutateAsync(dto);
		nav("/estudiantes");
  	}

	return (
		<div className="max-w-5xl mx-auto px-6 py-10">
      		<div className="flex items-center justify-between mb-6">
				<h1 className="text-3xl font-semibold text-emerald-900">
					Editar estudiante #{estudianteId}
				</h1>

				<Link to="/estudiantes" 
					className="px-4 py-2 text-sm rounded-full border border-emerald-500 text-emerald-700 hover:bg-emerald-50 transition">
						Cancelar
				</Link>
      		</div>

			{/* 🔴 Mensaje de error de backend */}
			{mutationError && (
				<div className="mb-4 rounded-xl border border-red-300 bg-red-50 px-8 py-3 text-sm text-red-700">
				{mutationError.message}
				</div>
			)}

			<form onSubmit={handleSubmit(onSubmit)} className="bg-emerald-50 rounded-3xl px-8 py-8 shadow-sm">
				<div className="grid grid-cols-1 md:grid-cols-2 gap-x-10 gap-y-6">
					<FormSelect<EstudianteFormValues> label="Tipo de documento" name="tipoDocumentoId"
						register={register} error={undefined} // si no estás validando, puedes dejar undefined
						options={TIPOS_DOCUMENTO.map((t) => ({
							value: t.id,
							label: t.nombre,
						}))}
					/>

					<FormTextInput<EstudianteFormValues> label="Número de documento" name="numeroDocumento" isRequired
						register={register} error={errors.numeroDocumento} placeholder="Número de documento" />
										
					<FormTextInput<EstudianteFormValues> label="Apellido paterno" name="apellidoPaterno" isRequired
						register={register} error={errors.apellidoPaterno} placeholder="Ingrese el apellido Paterno" />

					<FormTextInput<EstudianteFormValues> label="Apellido materno" name="apellidoMaterno" isRequired
						register={register} error={errors.apellidoMaterno} placeholder="Ingrese el apellido materno" />
					
					<FormTextInput<EstudianteFormValues> label="Nombre" name="nombre" isRequired
						register={register} error={errors.nombre} placeholder="Ingrese el nombre" />

					<FormTextInput<EstudianteFormValues> label="Fecha de nacimiento" name="fechaNacimiento" type="date"
						register={register} error={errors.nombre} placeholder="Ingrese la fecha de nacimiento" isRequired />

					<FormSelect<EstudianteFormValues> label="Género" isRequired
						name="generoId" register={register} error={errors.generoId}
						options={GENEROS.map((t) => ({
							value: t.id,
							label: t.nombre,
						}))}
					/>
					
					<FormTextInput<EstudianteFormValues> label="Nombre del tutor" name="nombreTutor" isRequired
						register={register} error={errors.nombreTutor} placeholder="Ingrese el nombre del tutor" />

					<FormTextInput<EstudianteFormValues> label="Teléfono del tutor" name="telefonoTutor" isRequired
						register={register} error={errors.telefonoTutor} placeholder="Ingrese el teléfono del tutor" />

					<label className="flex items-center gap-2 cursor-pointer select-none text-gray-800">
						<input
							type="checkbox" {...register("estaActivo")}
							className="appearance-none w-5 h-5 border-2 border-teal-600 rounded-full bg-gray-100 
							checked:bg-teal-600 focus:outline-none focus:ring-2 focus:ring-teal-500 transition"
						/>
						<span>Está activo</span>
					</label>
				</div>

				<div className="w-full flex justify-center mt-8">
					<button
						type="submit" className="px-6 py-2 rounded-full bg-emerald-800 text-white font-medium
						hover:bg-emerald-900 disabled:opacity-60 disabled:cursor-not-allowed transition"
					>
						Guardar cambios
					</button>
				</div>
			</form>
    	</div>
  	);
}