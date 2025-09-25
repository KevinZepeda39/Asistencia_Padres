using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class RelPadreAlumno
    {
        [Key]
        public int IdRelacion { get; set; }

        [Required]
        public int IdPadre { get; set; }

        [Required]
        public int IdAlumno { get; set; }

        [Required]
        public string TipoRelacion { get; set; } = "Encargado";

        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        public bool Estado { get; set; } = true;

        // Propiedades de navegación
        public virtual Padre Padre { get; set; } = null!;
        public virtual Alumno Alumno { get; set; } = null!;
    }
}
