using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class Padre
    {
        [Key]
        public int IdPadre { get; set; }

        [Required(ErrorMessage = "El nombre completo es obligatorio")]
        [StringLength(100, ErrorMessage = "El nombre completo no puede exceder 100 caracteres")]
        public string NombreCompleto { get; set; } = string.Empty;

        [StringLength(20, ErrorMessage = "El DUI no puede exceder 20 caracteres")]
        public string? DUI { get; set; }

        [StringLength(30, ErrorMessage = "El documento de identidad no puede exceder 30 caracteres")]
        public string? DocumentoIdentidad { get; set; }

        [StringLength(15, ErrorMessage = "El teléfono no puede exceder 15 caracteres")]
        public string? Telefono { get; set; }

        [EmailAddress(ErrorMessage = "Formato de correo electrónico inválido")]
        [StringLength(100, ErrorMessage = "El correo no puede exceder 100 caracteres")]
        public string? Correo { get; set; }

        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        public bool Estado { get; set; } = true;

        // Propiedades de navegación
        public virtual ICollection<RelPadreAlumno> RelPadreAlumnos { get; set; } = new List<RelPadreAlumno>();
        public virtual ICollection<Asistencia> Asistencias { get; set; } = new List<Asistencia>();
    }
}
