using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class AlumnoConPadresViewModel
    {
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

        // Información de padres
        [Required(ErrorMessage = "Debe asignar al menos un padre o tutor")]
        public List<int> IdsPadres { get; set; } = new List<int>();

        public List<string> TiposRelacion { get; set; } = new List<string>();

        // Propiedades de navegación
        public virtual NivelEducativo? NivelActual { get; set; }
        public virtual ICollection<RelPadreAlumno> RelPadreAlumnos { get; set; } = new List<RelPadreAlumno>();
    }
}
