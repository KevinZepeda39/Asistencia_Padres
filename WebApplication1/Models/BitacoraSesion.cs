using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class BitacoraSesion
    {
        [Key]
        public int IdSesion { get; set; }

        [Required]
        public int IdUsuario { get; set; }

        public DateTime FechaHoraInicio { get; set; } = DateTime.Now;

        [StringLength(45, ErrorMessage = "La dirección IP no puede exceder 45 caracteres")]
        public string? DireccionIP { get; set; }

        public DateTime? FechaHoraFin { get; set; }

        // Propiedades de navegación
        public virtual Usuario Usuario { get; set; } = null!;
    }
}
