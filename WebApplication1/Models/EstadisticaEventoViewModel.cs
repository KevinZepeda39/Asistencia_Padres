namespace WebApplication1.Models
{
    public class EstadisticaEventoViewModel
    {
        public string Evento { get; set; } = string.Empty;
        public DateTime Fecha { get; set; }
        public int Total { get; set; }
        public int Presentes { get; set; }
        public int Ausentes { get; set; }
        public int Justificados { get; set; }
        public double PorcentajeAsistencia { get; set; }
    }
}
