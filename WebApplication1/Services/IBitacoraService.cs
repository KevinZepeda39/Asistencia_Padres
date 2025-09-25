namespace WebApplication1.Services
{
    public interface IBitacoraService
    {
        Task<bool> RegistrarConsultaAsync(int idUsuario, string descripcionConsulta);
    }
}
