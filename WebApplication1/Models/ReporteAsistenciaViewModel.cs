namespace WebApplication1.Models
{
    public class ReporteAsistenciaViewModel
    {
        public int IdEvento { get; set; }
        public string NombreEvento { get; set; } = string.Empty;
        public DateTime Fecha { get; set; }
        public string Lugar { get; set; } = string.Empty;
        public int IdAlumno { get; set; }
        public string NombreAlumno { get; set; } = string.Empty;
        public string Carnet { get; set; } = string.Empty;
        public string Seccion { get; set; } = string.Empty;
        public int IdPadre { get; set; }
        public string NombrePadre { get; set; } = string.Empty;
        public string TipoRelacion { get; set; } = string.Empty;
        public string EstadoAsistencia { get; set; } = string.Empty;
        public string Observaciones { get; set; } = string.Empty;
        public DateTime FechaRegistro { get; set; }
    }
}
