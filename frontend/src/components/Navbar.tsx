// src/components/Navbar.tsx
//import { NavLink } from "react-router-dom";


import { NavLink, Link } from "react-router-dom";
import { useState } from "react";



export function Navbar() {
    //agregado po adrian
  const [isOpenCatalogo, setIsOpenCatalogo] = useState(false);



    return (
        <header className="bg-emerald-700 text-white sticky top-0 z-10">
            <nav className="max-w-6xl mx-auto flex items-center justify-between py-3">
                {/* Logo / título */}
                <div>
                    <h1 className="text-xl font-semibold">
                        Sistema de gestión docente
                    </h1>
                    <p className="text-xs text-emerald-100">
                        Bitácora y control académico
                    </p>
                </div>

                {/* Menú */}
                <ul className="flex gap-6 text-sm">
                    <li>
                        <NavLink
                            to="/planificacion"
                            className={({ isActive }) =>
                            `pb-1 border-b-2 ${
                                isActive
                                    ? "border-white font-semibold"
                                    : "border-transparent hover:border-emerald-200"
                                }`
                            }
                        >
                            Planificación
                        </NavLink>
                    </li>


                    <li>
                        <NavLink
                            to="/estudiantes"
                            className={({ isActive }) =>
                            `pb-1 border-b-2 ${
                                isActive
                                    ? "border-white font-semibold"
                                    : "border-transparent hover:border-emerald-200"
                                }`
                            }
                        >
                            Estudiantes
                        </NavLink>
                    </li>




    {/* --- DROPDOWN CATALOGO --- */}
          <li className="relative">
            <button
              onClick={() => setIsOpenCatalogo(!isOpenCatalogo)}
              className="pb-1 border-b-2 border-transparent hover:border-emerald-200 flex items-center gap-1"
            >
              Catálogo ▾
            </button>

            {isOpenCatalogo && (
              <div className="absolute right-0 mt-2 w-48 bg-white text-gray-900 rounded-lg shadow-lg py-2 z-50">

                <Link
                  to="/areas"
                  onClick={() => setIsOpenCatalogo(false)}
                  className="block px-4 py-2 hover:bg-emerald-100"
                >
                  Áreas Curriculares
                </Link>

                <Link
                  to="/competencia"
                  onClick={() => setIsOpenCatalogo(false)}
                  className="block px-4 py-2 hover:bg-emerald-100"
                >
                  Competencias
                </Link>

                <Link
                  to="/capacidad"
                  onClick={() => setIsOpenCatalogo(false)}
                  className="block px-4 py-2 hover:bg-emerald-100"
                >
                  Capacidades
                </Link>

              </div>
            )}





                    </li>

                </ul>
            </nav>
        </header>
    );
}