using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Services
{
    public class AuthenticationService : IAuthenticationService
    {
        private readonly ApplicationDbContext _context;

        public AuthenticationService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Usuario?> AuthenticateAsync(string nombreUsuario, string contraseña)
        {
            var usuario = await _context.Usuarios
                .FirstOrDefaultAsync(u => u.NombreUsuario == nombreUsuario && u.Estado);

            if (usuario != null && VerifyPassword(contraseña, usuario.ContraseñaHash))
            {
                return usuario;
            }

            return null;
        }

        public async Task<bool> RegisterSessionAsync(int idUsuario, string? direccionIP)
        {
            try
            {
                var sesion = new BitacoraSesion
                {
                    IdUsuario = idUsuario,
                    DireccionIP = direccionIP,
                    FechaHoraInicio = DateTime.Now
                };

                _context.BitacoraSesiones.Add(sesion);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> CloseSessionAsync(int idUsuario)
        {
            try
            {
                var sesionActiva = await _context.BitacoraSesiones
                    .Where(s => s.IdUsuario == idUsuario && s.FechaHoraFin == null)
                    .OrderByDescending(s => s.FechaHoraInicio)
                    .FirstOrDefaultAsync();

                if (sesionActiva != null)
                {
                    sesionActiva.FechaHoraFin = DateTime.Now;
                    await _context.SaveChangesAsync();
                    return true;
                }

                return false;
            }
            catch
            {
                return false;
            }
        }

        public string HashPassword(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                return Convert.ToHexString(hashedBytes).ToLower();
            }
        }

        public bool VerifyPassword(string password, string hash)
        {
            var hashedPassword = HashPassword(password);
            return hashedPassword.Equals(hash, StringComparison.OrdinalIgnoreCase);
        }
    }
}
