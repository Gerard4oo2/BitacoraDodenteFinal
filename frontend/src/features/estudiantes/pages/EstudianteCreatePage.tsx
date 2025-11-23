// src/features/estudiantes/EstudianteCreatePage.tsx
import { useForm } from "react-hook-form";
import { useCrearEstudiante } from "../hooks/useEstudiantes";
import { Link, useNavigate } from "react-router-dom";
import type { EstudianteDto } from "../../../types/estudiante";
import { TIPOS_DOCUMENTO, GENEROS } from "../../../data/catalogos";
import { FormSelect } from "../../../components/form/FormSelect";
import { FormTextInput } from "../../../components/form/FormTextInput";
import type { EstudianteFormValues } from "../types/EstudianteFromValues";

export function EstudianteCreatePage() {
	const { mutateAsync, error: mutationError } = useCrearEstudiante();
	const nav = useNavigate();

  	const {
		register,
		handleSubmit,
		formState: { errors },
  	} = useForm<EstudianteFormValues>({
      defaultValues: {
        tipoDocumentoId: "",
        generoId: "",
        estaActivo: true,
        fechaNacimiento: new Date().toISOString().split("T")[0],
        numeroDocumento: "",
        apellidoPaterno: "",
        apellidoMaterno: "",
        nombre: "",
        nombreTutor: "",
        telefonoTutor: "",
      },
  	});

  async function onSubmit(values: EstudianteFormValues) {
    console.log("SUBMIT values =>", values); // 👈 comprueba en la consola

    const tipoDoc =
      TIPOS_DOCUMENTO.find((t) => t.id === Number(values.tipoDocumentoId)) ??
      null;

    const genero =
      GENEROS.find((g) => g.id === Number(values.generoId)) ?? null;

    const dto: EstudianteDto = {
      estudianteId: 0,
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

    const resultado = await mutateAsync(dto);
    console.log("RESULTADO API =>", resultado);

    nav("/estudiantes");
  }

  return (
    <div className="max-w-5xl mx-auto px-6 py-10">
      <div className="flex items-center justify-between mb-6">
        <h1 className="text-3xl font-semibold text-emerald-900">
          Nuevo estudiante
        </h1>

        <Link to="/estudiantes"
          className="px-4 py-2 text-sm rounded-full border border-emerald-500 text-emerald-700 hover:bg-emerald-50 transition"
        >
          Cancelar
        </Link>
      </div>

	  {/* 🔴 Mensaje de error de backend */}
      {mutationError && (
        <div className="mb-4 rounded-xl border border-red-300 bg-red-50 px-8 py-3 text-sm text-red-700">
          {mutationError.message}
        </div>
      )}

      <form
        onSubmit={handleSubmit(onSubmit)}
        className="bg-emerald-50 rounded-3xl px-8 py-8 shadow-sm"
      >
        <div className="grid grid-cols-1 md:grid-cols-2 gap-x-10 gap-y-6">
          <FormSelect<EstudianteFormValues>
            label="Tipo de documento"
            name="tipoDocumentoId"
            register={register}
            error={errors.tipoDocumentoId}
            isRequired
            options={TIPOS_DOCUMENTO.map((t) => ({
              value: t.id,
              label: t.nombre,
            }))}
          />

          <FormTextInput<EstudianteFormValues>
            label="Número de documento"
            name="numeroDocumento"
            register={register}
            error={errors.numeroDocumento}
            placeholder="Número de documento"
            isRequired
          />

          <FormTextInput<EstudianteFormValues>
            label="Apellido paterno"
            name="apellidoPaterno"
            register={register}
            error={errors.apellidoPaterno}
            placeholder="Ingrese el apellido paterno"
            isRequired
          />

          <FormTextInput<EstudianteFormValues>
            label="Apellido materno"
            name="apellidoMaterno"
            register={register}
            error={errors.apellidoMaterno}
            placeholder="Ingrese el apellido materno"
            isRequired
          />

          <FormTextInput<EstudianteFormValues>
            label="Nombre"
            name="nombre"
            register={register}
            error={errors.nombre}
            placeholder="Ingrese el nombre"
            isRequired
          />

          <FormTextInput<EstudianteFormValues>
            label="Fecha de nacimiento"
            name="fechaNacimiento"
            type="date"
            register={register}
            error={errors.fechaNacimiento}
            isRequired
          />

          <FormSelect<EstudianteFormValues>
            label="Género"
            name="generoId"
            register={register}
            error={errors.generoId}
            isRequired
            options={GENEROS.map((g) => ({
              value: g.id,
              label: g.nombre,
            }))}
          />

          <FormTextInput<EstudianteFormValues>
            label="Nombre del tutor"
            name="nombreTutor"
            register={register}
            error={errors.nombreTutor}
            placeholder="Ingrese el nombre del tutor"
            isRequired
          />

          <FormTextInput<EstudianteFormValues>
            label="Teléfono del tutor"
            name="telefonoTutor"
            register={register}
            error={errors.telefonoTutor}
            placeholder="Ingrese el teléfono del tutor"
            isRequired
          />

          <label className="flex items-center gap-2 cursor-pointer select-none text-gray-800">
            <input
              type="checkbox"
              {...register("estaActivo")}
              className="appearance-none w-5 h-5 border-2 border-teal-600 rounded-full bg-gray-100 
                         checked:bg-teal-600 focus:outline-none focus:ring-2 focus:ring-teal-500 transition"
            />
            <span>Está activo</span>
          </label>
        </div>

        <div className="w-full flex justify-center mt-8">
          <button
            type="submit"
            className="px-6 py-2 rounded-full bg-emerald-800 text-white font-medium
                       hover:bg-emerald-900 disabled:opacity-60 disabled:cursor-not-allowed transition"
          >
            Guardar cambios
          </button>
        </div>
      </form>
    </div>
  );
}