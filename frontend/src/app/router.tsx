import { createBrowserRouter } from "react-router-dom";
import { EstudiantesListPage } from "../features/estudiantes/pages/EstudiantesListPage";
import { EstudianteCreatePage } from "../features/estudiantes/pages/EstudianteCreatePage";
import { EstudianteEditPage } from "../features/estudiantes/pages/EstudianteEditPage";
import { MainLayout } from "../layouts/MainLayout";
import HomePage from "../pages/HomePage";
import EstudiantePanelPage from "../features/estudiantes/pages/EstudiantePanelPage";
import CompetenciaListPage from "../features/competencia/pages/CompetenciaListPage";
import CapacidadListPage from "../features/capacidad/pages/CapacidadListPage";
import PlanificacionesPage from "../features/planificacion/pages/PlanificacionesPage";
import SesionesPage from "../features/planificacion/pages/SesionesPage";
//agregado por adrian 0:26
import EstudiantePage from "../features/estudiantes/pages/EstudiantePage";




/* export const router = createBrowserRouter([
  { path: "/", element: <EstudiantesListPage /> },
  { path: "/estudiantes", element: <EstudiantesListPage /> },
  { path: "/estudiantes/nuevo", element: <EstudianteCreatePage /> },
  { path: "/estudiantes/:id", element: <EstudianteEditPage /> },
]); */

export const router = createBrowserRouter([
  {
    element: <MainLayout />,
    children: [
      {
        path: "/",
        element: <HomePage />,
      },

      // ESTUDIANTE
      {
        path: "/estudiantes",
        element: <EstudiantesListPage />,
      },
      {
        path: "/estudiantes/nuevo",
        element: <EstudianteCreatePage />,
      },
     
      // 👉 MÓDULO DEL ESTUDIANTE
      {
        path: "/estudiantes/:id",
        element: <EstudiantePage />,
      },

      // 👉 EDICIÓN DEL ESTUDIANTE
      {
        path: "/estudiantes/editar/:id",
        element: <EstudianteEditPage />,
      },



      {
        path: "/estudiantes/modulo",
        element: <EstudiantePanelPage />
      }, 
      {
        path: "/competencia",
        element: <CompetenciaListPage />
      },
      {
        path: "/capacidad",
        element: <CapacidadListPage />
      },

      // PLANIFICACION
      {
        path: "/planificacion",
        element: <PlanificacionesPage />
      },
      {
        path: "/planificacion/:idPlanificacion/sesiones", 
        element: <SesionesPage />
      }
    ],
  },
]);