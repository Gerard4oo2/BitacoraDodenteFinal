type ErrorPageProps = {
    message: string;
};

export default function ErrorPageProps({ message }: ErrorPageProps) {
    return (
        <div className="h-full flex flex-col justify-center text-center items-center">
            <p className="text-gray-600 flex items-center gap-2">
                <span>
                    <svg xmlns="http://www.w3.org/2000/svg" fill="none" viewBox="0 0 24 24" stroke-width="1.5" stroke="currentColor" className="size-6">
                        <path stroke-linecap="round" stroke-linejoin="round" d="M12 9v3.75m9-.75a9 9 0 1 1-18 0 9 9 0 0 1 18 0Zm-9 3.75h.008v.008H12v-.008Z" />
                    </svg>

                </span>
                Error: {message}
            </p>
        </div>
    );
}