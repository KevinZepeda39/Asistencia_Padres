using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class NivelEducativo
    {
        [Key]
        public int IdNivel { get; set; }

        [Required(ErrorMessage = "El nombre del nivel es obligatorio")]
        [StringLength(50, ErrorMessage = "El nombre del nivel no puede exceder 50 caracteres")]
        public string NombreNivel { get; set; } = string.Empty;

        [StringLength(10, ErrorMessage = "La sección no puede exceder 10 caracteres")]
        public string? Seccion { get; set; }

        [Required(ErrorMessage = "El año lectivo es obligatorio")]
        public int AñoLectivo { get; set; }

        public bool Estado { get; set; } = true;

        // Propiedades de navegación
        public virtual ICollection<Alumno> Alumnos { get; set; } = new List<Alumno>();
        public virtual ICollection<HistorialNivel> HistorialNiveles { get; set; } = new List<HistorialNivel>();
    }
}
