import { Outlet } from "react-router-dom";
import { Navbar } from "../components/Navbar";

export function MainLayout() {
    return (
        <div className="h-screen flex flex-col">
            {/* SIDEBAR */}
            <Navbar />

            {/* CONTENIDO */}
            <main className="flex-1 overflow-y-auto">
                <Outlet /> {/* aquí se renderizan las páginas */}
            </main>
        </div>
    );
}