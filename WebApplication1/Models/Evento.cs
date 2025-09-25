using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class Evento
    {
        [Key]
        public int IdEvento { get; set; }

        [Required(ErrorMessage = "El nombre del evento es obligatorio")]
        [StringLength(100, ErrorMessage = "El nombre del evento no puede exceder 100 caracteres")]
        public string NombreEvento { get; set; } = string.Empty;

        [Required(ErrorMessage = "La fecha del evento es obligatoria")]
        public DateTime Fecha { get; set; }

        public TimeSpan? HoraInicio { get; set; }

        public TimeSpan? HoraFin { get; set; }

        [StringLength(100, ErrorMessage = "El lugar no puede exceder 100 caracteres")]
        public string? Lugar { get; set; }

        public string? Descripcion { get; set; }

        [Required]
        public string TipoEvento { get; set; } = "Reunión";

        [Required]
        public string Estado { get; set; } = "Programado";

        public DateTime FechaCreacion { get; set; } = DateTime.Now;

        // Propiedades de navegación
        public virtual ICollection<Asistencia> Asistencias { get; set; } = new List<Asistencia>();
    }
}
