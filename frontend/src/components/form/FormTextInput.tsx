// src/components/form/FormTextInput.tsx
import type {
  FieldError,
  FieldValues,
  Path,
  UseFormRegister,
} from "react-hook-form";

type FormTextInputProps<TFormValues extends FieldValues> = {
  label: string;
  name: Path<TFormValues>;
  register: UseFormRegister<TFormValues>;
  error?: FieldError;
  type?: string;
  placeholder?: string;
  isRequired?: boolean | string; // true o mensaje personalizado
};

export function FormTextInput<TFormValues extends FieldValues>({
  label,
  name,
  register,
  error,
  type = "text",
  placeholder,
  isRequired,
}: FormTextInputProps<TFormValues>) {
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
      <input
        type={type}
        placeholder={placeholder}
        {...register(name, validation)}
        className="w-full rounded-xl border border-teal-500 bg-gray-100 px-4 py-2 
                   focus:outline-none focus:ring-teal-500 focus:bg-white transition"
      />

      {error && (
        <span style={{ color: "#dc2626", fontSize: "0.8rem" }}>
          {error.message || `${label} es obligatorio`}
        </span>
      )}
    </div>
  );
}
