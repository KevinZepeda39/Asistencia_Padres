namespace WebApplication1.Models
{
    public class EstadisticaSeccionViewModel
    {
        public string Seccion { get; set; } = string.Empty;
        public int Total { get; set; }
        public int Presentes { get; set; }
        public int Ausentes { get; set; }
        public int Justificados { get; set; }
        public double PorcentajeAsistencia { get; set; }
    }
}
