import type { CapacidadDto } from "../../../types/capacidad";

export const capacidadesFake: CapacidadDto[] = [

    // ----------------------------------------------------------
    // 1. COMUNICACIÓN
    // ----------------------------------------------------------

    // Se comunica oralmente
    { capacidadId: 1, competenciaId: 1, descripcion: "Obtiene información del texto oral." },
    { capacidadId: 2, competenciaId: 1, descripcion: "Infiere e interpreta información del texto oral." },
    { capacidadId: 3, competenciaId: 1, descripcion: "Adecúa, organiza y desarrolla ideas de forma coherente y cohesionada." },
    { capacidadId: 4, competenciaId: 1, descripcion: "Utiliza recursos no verbales y paraverbales estratégicamente." },
    { capacidadId: 5, competenciaId: 1, descripcion: "Interactúa estratégicamente con distintos interlocutores." },
    { capacidadId: 6, competenciaId: 1, descripcion: "Reflexiona y evalúa forma, contenido y contexto del texto oral." },

    // Lee textos escritos
    { capacidadId: 7, competenciaId: 2, descripcion: "Obtiene información del texto escrito." },
    { capacidadId: 8, competenciaId: 2, descripcion: "Infiere e interpreta información del texto escrito." },
    { capacidadId: 9, competenciaId: 2, descripcion: "Reflexiona y evalúa la forma, contenido y contexto del texto escrito." },

    // Escribe textos
    { capacidadId: 10, competenciaId: 3, descripcion: "Adecúa el texto a la situación comunicativa." },
    { capacidadId: 11, competenciaId: 3, descripcion: "Organiza y desarrolla ideas de forma coherente y cohesionada." },
    { capacidadId: 12, competenciaId: 3, descripcion: "Utiliza convenciones del lenguaje escrito de forma pertinente." },
    { capacidadId: 13, competenciaId: 3, descripcion: "Reflexiona y evalúa forma, contenido y contexto del texto escrito." },


    // ----------------------------------------------------------
    // 2. MATEMÁTICA
    // ----------------------------------------------------------

    // Forma, movimiento y localización
    { capacidadId: 14, competenciaId: 5, descripcion: "Modela objetos con formas geométricas y sus transformaciones." },
    { capacidadId: 15, competenciaId: 5, descripcion: "Comunica comprensión de formas y relaciones geométricas." },
    { capacidadId: 16, competenciaId: 5, descripcion: "Usa estrategias para orientarse en el espacio." },
    { capacidadId: 17, competenciaId: 5, descripcion: "Argumenta sobre relaciones geométricas." },

    // Cantidad
    { capacidadId: 18, competenciaId: 4, descripcion: "Traduce cantidades a expresiones numéricas." },
    { capacidadId: 19, competenciaId: 4, descripcion: "Comunica comprensión sobre números y operaciones." },
    { capacidadId: 20, competenciaId: 4, descripcion: "Usa estrategias de estimación y cálculo." },
    { capacidadId: 21, competenciaId: 4, descripcion: "Argumenta relaciones numéricas y operaciones." },

    // Regularidad, equivalencia y cambio
    { capacidadId: 22, competenciaId: 5, descripcion: "Traduce datos a expresiones algebraicas y gráficas." },
    { capacidadId: 23, competenciaId: 5, descripcion: "Comunica comprensión de relaciones algebraicas." },
    { capacidadId: 24, competenciaId: 5, descripcion: "Usa estrategias para encontrar equivalencias y reglas generales." },
    { capacidadId: 25, competenciaId: 5, descripcion: "Argumenta relaciones de cambio y equivalencia." },

    // Gestión de datos e incertidumbre
    { capacidadId: 26, competenciaId: 6, descripcion: "Representa datos con gráficos y medidas estadísticas o probabilísticas." },
    { capacidadId: 27, competenciaId: 6, descripcion: "Comunica comprensión de conceptos estadísticos y probabilísticos." },
    { capacidadId: 28, competenciaId: 6, descripcion: "Usa estrategias para recopilar y procesar datos." },
    { capacidadId: 29, competenciaId: 6, descripcion: "Sustenta conclusiones basadas en la información." },


    // ----------------------------------------------------------
    // 3. PERSONAL SOCIAL
    // ----------------------------------------------------------

    // Construye su identidad
    { capacidadId: 30, competenciaId: 7, descripcion: "Se valora a sí mismo." },
    { capacidadId: 32, competenciaId: 7, descripcion: "Autorregula sus emociones." },
    { capacidadId: 33, competenciaId: 7, descripcion: "Vive su sexualidad de manera plena y responsable." },

    // Participa democráticamente
    { capacidadId: 34, competenciaId: 8, descripcion: "Interactúa con todas las personas." },
    { capacidadId: 35, competenciaId: 8, descripcion: "Maneja conflictos de manera constructiva." },
    { capacidadId: 36, competenciaId: 8, descripcion: "Construye normas y asume acuerdos." },
    { capacidadId: 37, competenciaId: 8, descripcion: "Delibera sobre asuntos públicos." },
    { capacidadId: 38, competenciaId: 8, descripcion: "Participa en acciones que promueven el bienestar común." },

    // Interpreta procesos históricos
    { capacidadId: 39, competenciaId: 9, descripcion: "Interpreta críticamente fuentes diversas." },
    { capacidadId: 40, competenciaId: 9, descripcion: "Comprende el tiempo histórico." },
    { capacidadId: 41, competenciaId: 9, descripcion: "Elabora explicaciones sobre procesos históricos." },

    // Gestión del ambiente
    { capacidadId: 42, competenciaId: 10, descripcion: "Comprende relaciones entre elementos naturales y sociales." },
    { capacidadId: 43, competenciaId: 10, descripcion: "Maneja fuentes de información geográfica y ambiental." },
    { capacidadId: 44, competenciaId: 10, descripcion: "Genera acciones para conservar el ambiente." },

    // Gestión económica
    { capacidadId: 45, competenciaId: 11, descripcion: "Comprende relaciones del sistema económico y financiero." },
    { capacidadId: 46, competenciaId: 11, descripcion: "Toma decisiones económicas y financieras." },


    // ----------------------------------------------------------
    // 4. CIENCIA Y TECNOLOGÍA
    // ----------------------------------------------------------

    // Indagación científica
    { capacidadId: 47, competenciaId: 12, descripcion: "Problematiza situaciones para la indagación." },
    { capacidadId: 48, competenciaId: 12, descripcion: "Diseña estrategias de indagación." },
    { capacidadId: 49, competenciaId: 12, descripcion: "Genera y registra datos e información." },
    { capacidadId: 50, competenciaId: 12, descripcion: "Analiza datos e información." },
    { capacidadId: 51, competenciaId: 12, descripcion: "Evalúa y comunica proceso y resultados de la indagación." },

    // Explica el mundo físico
    { capacidadId: 52, competenciaId: 13, descripcion: "Comprende y usa conocimientos científicos." },
    { capacidadId: 53, competenciaId: 13, descripcion: "Evalúa implicancias del saber científico y tecnológico." },

    // Soluciones tecnológicas
    { capacidadId: 54, competenciaId: 14, descripcion: "Determina una alternativa de solución tecnológica." },
    { capacidadId: 55, competenciaId: 14, descripcion: "Diseña alternativas tecnológicas." },
    { capacidadId: 56, competenciaId: 14, descripcion: "Implementa y valida soluciones tecnológicas." },
    { capacidadId: 57, competenciaId: 14, descripcion: "Evalúa funcionamiento e impacto de la solución." },


// ----------------------------------------------------------
// 5. EDUCACIÓN RELIGIOSA
// ----------------------------------------------------------

// Construye su identidad religiosa (competenciaId = 15)
{ capacidadId: 58, competenciaId: 15, descripcion: "Conoce a Dios y Asume su identidad religiosa como persona digna, libre y trascendente." },
{ capacidadId: 59, competenciaId: 15, descripcion: "Valora y respeta las manifestaciones religiosas de su entorno." },

// Asume la experiencia del encuentro personal con Dios (competenciaId = 16)
{ capacidadId: 60, competenciaId: 16, descripcion: "Transforma su entorno desde su experiencia de fe." },
{ capacidadId: 61, competenciaId: 16, descripcion: "Actúa coherentemente con su fe en situaciones de la vida diaria." },



// ----------------------------------------------------------
// 6. ARTE Y CULTURA
// ----------------------------------------------------------

// 🟦 Crea proyectos desde los lenguajes artísticos (competenciaId: 501)
{ capacidadId: 58, competenciaId: 17, descripcion: "Explora y experimenta con distintos lenguajes artísticos." },
{ capacidadId: 59, competenciaId: 17, descripcion: "Aplica procesos creativos en la elaboración de proyectos artísticos." },
{ capacidadId: 60, competenciaId: 17, descripcion: "Evalúa y comunica los procesos y resultados de sus proyectos artísticos." },

// 🟪 Aprecia de manera crítica manifestaciones artístico-culturales (competenciaId: 502)
{ capacidadId: 61, competenciaId: 18, descripcion: "Percibe manifestaciones artístico-culturales de su entorno." },
{ capacidadId: 62, competenciaId: 18, descripcion: "Contextualiza manifestaciones artístico-culturales." },
{ capacidadId: 63, competenciaId: 18, descripcion: "Reflexiona crítica y creativamente sobre manifestaciones artístico-culturales." },




// ----------------------------------------------------------
// 3. PERSONAL SOCIAL
// ----------------------------------------------------------

// COMPETENCIA 19 – Construye su identidad
{ capacidadId: 64, competenciaId: 19, descripcion: "Se valora a sí mismo." },
{ capacidadId: 65, competenciaId: 19, descripcion: "Autorregula sus emociones." },
{ capacidadId: 66, competenciaId: 19, descripcion: "Vive su sexualidad de manera plena y responsable." },

// COMPETENCIA 20 – Convive y participa democráticamente en la búsqueda del bien común
{ capacidadId: 67, competenciaId: 20, descripcion: "Interactúa con todas las personas." },
{ capacidadId: 68, competenciaId: 20, descripcion: "Maneja conflictos de manera constructiva." },
{ capacidadId: 69, competenciaId: 20, descripcion: "Construye normas y asume acuerdos y leyes." },
{ capacidadId: 70, competenciaId: 20, descripcion: "Delibera sobre asuntos públicos." },
{ capacidadId: 71, competenciaId: 20, descripcion: "Participa en acciones que promueven el bienestar común." },

// COMPETENCIA 21 – Construye interpretaciones históricas
{ capacidadId: 72, competenciaId: 21, descripcion: "Interpreta críticamente fuentes diversas." },
{ capacidadId: 73, competenciaId: 22, descripcion: "Comprende el tiempo histórico." },
{ capacidadId: 74, competenciaId: 22, descripcion: "Elabora explicaciones sobre procesos históricos." },

// COMPETENCIA 22 – Gestiona responsablemente el espacio y el ambiente
{ capacidadId: 75, competenciaId: 22, descripcion: "Comprende relaciones entre elementos naturales y sociales." },
{ capacidadId: 76, competenciaId: 22, descripcion: "Maneja fuentes para comprender el espacio geográfico y el ambiente." },
{ capacidadId: 77, competenciaId: 22, descripcion: "Genera acciones para conservar el ambiente local y global." },

// COMPETENCIA 23 – Gestiona responsablemente los recursos económicos
{ capacidadId: 78, competenciaId: 23, descripcion: "Comprende relaciones del sistema económico y financiero." },
{ capacidadId: 79, competenciaId: 23, descripcion: "Toma decisiones económicas y financieras." },






];
