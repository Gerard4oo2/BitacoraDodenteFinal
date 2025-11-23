// src/components/form/FormSelect.tsx
import type {
  FieldError,
  FieldValues,
  Path,
  UseFormRegister,
} from "react-hook-form";

type Option = {
  value: string | number;
  label: string;
};

type FormSelectProps<TFormValues extends FieldValues> = {
  label: string;
  name: Path<TFormValues>;
  register: UseFormRegister<TFormValues>;
  error?: FieldError;
  options: Option[];
  isRequired?: boolean | string;
};

export function FormSelect<TFormValues extends FieldValues>({
  label,
  name,
  register,
  error,
  options,
  isRequired,
}: FormSelectProps<TFormValues>) {
  const validation =
    isRequired !== undefined
      ? {
          required:
            typeof isRequired === "string"
              ? isRequired
              : `${label} es obligatorio`,
        }
      : undefined;

  return (
    <div style={{ display: "flex", flexDirection: "column", gap: "0.25rem" }}>
      <label>{label}</label>
      <select
        {...register(name, validation)}
        className="w-full rounded-xl border border-teal-500 bg-gray-100 px-4 py-2 focus:outline-none focus:ring-teal-500 focus:bg-white transition"
      >
        <option value="">Selecciona una opción.</option>
        {options.map((o) => (
          <option key={o.value} value={o.value}>
            {o.label}
          </option>
        ))}
      </select>
      {error && (
        <span style={{ color: "#dc2626", fontSize: "0.8rem" }}>
          {error.message || `${label} es obligatorio`}
        </span>
      )}
    </div>
  );
}
