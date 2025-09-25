using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class HistorialNivel
    {
        [Key]
        public int IdHistorial { get; set; }

        [Required]
        public int IdAlumno { get; set; }

        [Required]
        public int IdNivel { get; set; }

        [Required(ErrorMessage = "El año lectivo es obligatorio")]
        public int AñoLectivo { get; set; }

        public DateTime? FechaInicio { get; set; }

        public DateTime? FechaFin { get; set; }

        [Required]
        public string Estado { get; set; } = "Activo";

        // Propiedades de navegación
        public virtual Alumno Alumno { get; set; } = null!;
        public virtual NivelEducativo Nivel { get; set; } = null!;
    }
}
