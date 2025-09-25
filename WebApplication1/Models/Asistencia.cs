using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class Asistencia
    {
        [Key]
        public int IdAsistencia { get; set; }

        [Required]
        public int IdEvento { get; set; }

        [Required]
        public int IdPadre { get; set; }

        [Required]
        public int IdAlumno { get; set; }

        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        [Required]
        public string Estado { get; set; } = "Ausente";

        public string? Observaciones { get; set; }

        // Propiedades de navegación
        public virtual Evento Evento { get; set; } = null!;
        public virtual Padre Padre { get; set; } = null!;
        public virtual Alumno Alumno { get; set; } = null!;
    }
}
