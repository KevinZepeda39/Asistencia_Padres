using WebApplication1.Models;

namespace WebApplication1.Services
{
    public interface IValidacionAlumnoService
    {
        Task<bool> AlumnoTienePadresAsync(int idAlumno);
        Task<List<Alumno>> ObtenerAlumnosSinPadresAsync();
        Task<bool> ValidarAlumnoConPadresAsync(AlumnoConPadresViewModel alumno);
        Task<string> CrearRelacionesPadresAsync(int idAlumno, List<int> idsPadres, List<string> tiposRelacion);
    }
}
