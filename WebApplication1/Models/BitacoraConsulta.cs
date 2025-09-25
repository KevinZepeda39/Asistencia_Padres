using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class BitacoraConsulta
    {
        [Key]
        public int IdConsulta { get; set; }

        [Required]
        public int IdUsuario { get; set; }

        public DateTime FechaHora { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "La descripción de la consulta es obligatoria")]
        public string DescripcionConsulta { get; set; } = string.Empty;

        // Propiedades de navegación
        public virtual Usuario Usuario { get; set; } = null!;
    }
}
