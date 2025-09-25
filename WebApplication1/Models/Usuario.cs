using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class Usuario
    {
        [Key]
        public int IdUsuario { get; set; }

        [Required(ErrorMessage = "El nombre de usuario es obligatorio")]
        [StringLength(50, ErrorMessage = "El nombre de usuario no puede exceder 50 caracteres")]
        public string NombreUsuario { get; set; } = string.Empty;

        [Required(ErrorMessage = "La contraseña es obligatoria")]
        public string ContraseñaHash { get; set; } = string.Empty;

        [Required]
        public string Rol { get; set; } = "Usuario";

        public DateTime FechaCreacion { get; set; } = DateTime.Now;

        public bool Estado { get; set; } = true;

        // Propiedades de navegación
        public virtual ICollection<BitacoraSesion> BitacoraSesiones { get; set; } = new List<BitacoraSesion>();
        public virtual ICollection<BitacoraConsulta> BitacoraConsultas { get; set; } = new List<BitacoraConsulta>();
    }
}
