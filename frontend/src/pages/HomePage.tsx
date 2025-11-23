export default function HomePage() {
    return (
        <div style={{ backgroundImage: "url('/fondo-home.png')" }}
            className="h-full bg-cover bg-center text-white px-16 py-12 flex flex-col justify-center">
            <div className="max-w-6xl mx-auto">
                <div className="mb-12 text-center">
                    <h1 className="text-5xl mb-4 font-serif">
                        Sistema de gestión docente
                    </h1>
                    <p className="text-2xl font-semibold">¿Qué vamos a hacer hoy?</p>
                </div>

                <div className="grid grid-cols-3 gap-8">
                    <div className="p-8 rounded-2xl backdrop-blur shadow-2xl text-center bg-black/30">
                        <img src="" alt="" />
                        Marcar asistencia
                    </div>

                    <div className="p-8 rounded-2xl backdrop-blur shadow-2xl text-center bg-black/30">
                        <img src="" alt="" />
                        Registrar notas
                    </div>

                    <div className="p-8 rounded-2xl backdrop-blur shadow-2xl text-center bg-black/30">
                        <img src="" alt="" />
                        Gestionar estudiantes
                    </div>
                </div>
            </div>
        </div>
    )
}
