using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Services
{
    public class ValidacionAlumnoService : IValidacionAlumnoService
    {
        private readonly ApplicationDbContext _context;

        public ValidacionAlumnoService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<bool> AlumnoTienePadresAsync(int idAlumno)
        {
            var tienePadres = await _context.RelPadreAlumnos
                .AnyAsync(r => r.IdAlumno == idAlumno && r.Estado);
            
            return tienePadres;
        }

        public async Task<List<Alumno>> ObtenerAlumnosSinPadresAsync()
        {
            var alumnosSinPadres = await _context.Alumnos
                .Where(a => a.Estado)
                .Where(a => !_context.RelPadreAlumnos.Any(r => r.IdAlumno == a.IdAlumno && r.Estado))
                .Include(a => a.NivelActual)
                .OrderBy(a => a.NombreCompleto)
                .ToListAsync();

            return alumnosSinPadres;
        }

        public async Task<bool> ValidarAlumnoConPadresAsync(AlumnoConPadresViewModel alumno)
        {
            // Validar que tenga al menos un padre asignado
            if (alumno.IdsPadres == null || !alumno.IdsPadres.Any())
            {
                return false;
            }

            // Validar que los padres existan y estén activos
            var padresExisten = await _context.Padres
                .Where(p => alumno.IdsPadres.Contains(p.IdPadre) && p.Estado)
                .CountAsync();

            return padresExisten == alumno.IdsPadres.Count;
        }

        public async Task<string> CrearRelacionesPadresAsync(int idAlumno, List<int> idsPadres, List<string> tiposRelacion)
        {
            try
            {
                var relacionesCreadas = new List<string>();

                for (int i = 0; i < idsPadres.Count; i++)
                {
                    var idPadre = idsPadres[i];
                    var tipoRelacion = i < tiposRelacion.Count ? tiposRelacion[i] : "Encargado";

                    // Verificar que la relación no exista
                    var relacionExiste = await _context.RelPadreAlumnos
                        .AnyAsync(r => r.IdPadre == idPadre && r.IdAlumno == idAlumno && r.Estado);

                    if (!relacionExiste)
                    {
                        var nuevaRelacion = new RelPadreAlumno
                        {
                            IdPadre = idPadre,
                            IdAlumno = idAlumno,
                            TipoRelacion = tipoRelacion,
                            FechaRegistro = DateTime.Now,
                            Estado = true
                        };

                        _context.Add(nuevaRelacion);

                        // Obtener nombre del padre para el mensaje
                        var padre = await _context.Padres.FindAsync(idPadre);
                        relacionesCreadas.Add($"{padre?.NombreCompleto} ({tipoRelacion})");
                    }
                }

                await _context.SaveChangesAsync();
                return string.Join(", ", relacionesCreadas);
            }
            catch (Exception ex)
            {
                return $"Error al crear relaciones: {ex.Message}";
            }
        }
    }
}
