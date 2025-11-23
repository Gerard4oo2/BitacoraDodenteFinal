namespace BitacoraDocente.Intercambio.Dto
{
    public class ObservacionDto
    {
        public int ObservacionId { get; set; }
        public int EstudianteId { get; set; }
        public string Texto { get; set; } = string.Empty;
    }
}
