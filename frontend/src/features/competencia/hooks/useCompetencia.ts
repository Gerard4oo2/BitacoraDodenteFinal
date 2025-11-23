import { useEffect, useState } from "react";
import { listarCompetencias } from "../api/competencia.api";

export function useCompetenciasList() {
    const [competencias, setCompetencias] = useState([]);

    useEffect(() => {
        setCompetencias(listarCompetencias());
    }, []);

    return { competencias };
}
