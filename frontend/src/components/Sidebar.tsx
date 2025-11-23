// src/components/Sidebar.tsx
import { NavLink } from "react-router-dom";

export function Sidebar() {
  return (
        <aside className="w-64 bg-medium-sea-green h-screen flex flex-col">
            <nav className="flex-1 flex flex-col justify-center gap-8 px-6">
                <div>
                    <h3 className="text-lg font-semibold mb-3 text-white text-center">Planificación</h3>
                    <ul className="space-y-2">
                        <li>
                            <NavLink to="/estudiantes" className="flex items-center gap-3">
                                <span className="w-3 h-3 rounded-full bg-emerald-900" />
                                Planificaciones anuales
                            </NavLink>
                        </li>
                        <li>
                            <NavLink to="/asistencias" className="flex items-center gap-3">
                                <span className="w-3 h-3 rounded-full bg-emerald-900" />
                                Unidades didácticas
                            </NavLink>
                        </li>
                        <li>
                            <NavLink to="/asistencias" className="flex items-center gap-3">
                                <span className="w-3 h-3 rounded-full bg-emerald-900" />
                                Sesiones
                            </NavLink>
                        </li>
                    </ul>
                </div>

                <div>
                    <h3 className="text-lg font-semibold mb-3 text-white text-center">Catálogo</h3>
                    <ul className="space-y-2">
                        <li>
                            <NavLink to="/estudiantes" className="flex items-center gap-3">
                                <span className="w-3 h-3 rounded-full bg-emerald-900" />
                                Áreas curriculares
                            </NavLink>
                        </li>
                        <li>
                            <NavLink to="/asistencias" className="flex items-center gap-3">
                                <span className="w-3 h-3 rounded-full bg-emerald-900" />
                                Competencias
                            </NavLink>
                        </li>
                        <li>
                            <NavLink to="/asistencias" className="flex items-center gap-3">
                                <span className="w-3 h-3 rounded-full bg-emerald-900" />
                                Capacidades
                            </NavLink>
                        </li>
                    </ul>
                </div>

                <div>
                    <h3 className="text-lg font-semibold mb-3 text-white text-center">Estudiantes</h3>
                    <ul className="space-y-2">
                        <li>
                            <NavLink to="/estudiantes" className="flex items-center gap-3">
                                <span className="w-3 h-3 rounded-full bg-emerald-900" />
                                Gestión de estudiantes
                            </NavLink>
                        </li>
                        <li>
                            <NavLink to="/asistencias" className="flex items-center gap-3">
                                <span className="w-3 h-3 rounded-full bg-emerald-900" />
                                Registro de asistencias
                            </NavLink>
                        </li>
                        <li>
                            <NavLink to="/asistencias" className="flex items-center gap-3">
                                <span className="w-3 h-3 rounded-full bg-emerald-900" />
                                Registro de notas
                            </NavLink>
                        </li>
                    </ul>
                </div>

                <div className="text-center mt-7">
                    <NavLink to="/" className="bg-emerald-700 hover:bg-emerald-800 p-3 rounded-xl text-white duration-300">
                        Volver al inicio
                    </NavLink>
                </div>
            </nav>
        </aside>
    );
}