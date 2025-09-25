using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class Alumno
    {
        [Key]
        public int IdAlumno { get; set; }

        [Required(ErrorMessage = "El carnet es obligatorio")]
        [StringLength(20, ErrorMessage = "El carnet no puede exceder 20 caracteres")]
        public string Carnet { get; set; } = string.Empty;

        [Required(ErrorMessage = "El nombre completo es obligatorio")]
        [StringLength(100, ErrorMessage = "El nombre completo no puede exceder 100 caracteres")]
        public string NombreCompleto { get; set; } = string.Empty;

        [Required(ErrorMessage = "La fecha de nacimiento es obligatoria")]
        public DateTime FechaNacimiento { get; set; }

        public int? IdNivelActual { get; set; }

        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        public bool Estado { get; set; } = true;

        // Propiedades de navegación
        public virtual NivelEducativo? NivelActual { get; set; }
        public virtual ICollection<RelPadreAlumno> RelPadreAlumnos { get; set; } = new List<RelPadreAlumno>();
        public virtual ICollection<Asistencia> Asistencias { get; set; } = new List<Asistencia>();
        public virtual ICollection<HistorialNivel> HistorialNiveles { get; set; } = new List<HistorialNivel>();
    }
}
