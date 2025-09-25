using WebApplication1.Models;

namespace WebApplication1.Services
{
    public interface IAuthenticationService
    {
        Task<Usuario?> AuthenticateAsync(string nombreUsuario, string contraseña);
        Task<bool> RegisterSessionAsync(int idUsuario, string? direccionIP);
        Task<bool> CloseSessionAsync(int idUsuario);
        string HashPassword(string password);
        bool VerifyPassword(string password, string hash);
    }
}
