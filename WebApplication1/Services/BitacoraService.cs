using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Services
{
    public class BitacoraService : IBitacoraService
    {
        private readonly ApplicationDbContext _context;

        public BitacoraService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<bool> RegistrarConsultaAsync(int idUsuario, string descripcionConsulta)
        {
            try
            {
                var consulta = new BitacoraConsulta
                {
                    IdUsuario = idUsuario,
                    DescripcionConsulta = descripcionConsulta,
                    FechaHora = DateTime.Now
                };

                _context.BitacoraConsultas.Add(consulta);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
