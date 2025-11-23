import { RouterProvider } from "react-router-dom";
import { router } from "./router";
import { AppQueryClientProvider } from "../providers/QueryClientProvider";

export default function App() {
    return (
        <AppQueryClientProvider>
            <RouterProvider router={router} />
        </AppQueryClientProvider>
    );
}