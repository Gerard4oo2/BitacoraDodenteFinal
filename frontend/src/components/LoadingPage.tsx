type LoadingPageProps = {
  message?: string;
};

export default function LoadingPage({ message }: LoadingPageProps) {
    return (
        <div className="h-full flex flex-col justify-center text-center items-center">
            <p className="text-gray-600 flex items-center gap-2">
                <span>
                    <svg className="w-6 h-6 animate-spin text-gray-500" viewBox="0 0 50 50">
                        <circle cx="25" cy="25" r="20" fill="none" 
                                stroke="currentColor" stroke-width="5" 
                                stroke-linecap="round"
                                stroke-dasharray="31.4 31.4"></circle>
                    </svg>

                </span>
                Cargando {message}…
            </p>
        </div>
    );
}
