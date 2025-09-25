using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;
using WebApplication1.Services;

namespace WebApplication1.Controllers
{
    [Authorize]
    public class AlumnosController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IBitacoraService _bitacoraService;
        private readonly IValidacionAlumnoService _validacionAlumnoService;

        public AlumnosController(ApplicationDbContext context, IBitacoraService bitacoraService, IValidacionAlumnoService validacionAlumnoService)
        {
            _context = context;
            _bitacoraService = bitacoraService;
            _validacionAlumnoService = validacionAlumnoService;
        }

        // GET: Alumnos
        public async Task<IActionResult> Index()
        {
            // Registrar consulta en bitácora
            var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "0");
            await _bitacoraService.RegistrarConsultaAsync(userId, "Consulta de lista de Alumnos");

            var alumnos = await _context.Alumnos
                .Where(a => a.Estado)
                .Include(a => a.NivelActual)
                .Include(a => a.RelPadreAlumnos)
                    .ThenInclude(r => r.Padre)
                .OrderBy(a => a.NombreCompleto)
                .ToListAsync();

            return View(alumnos);
        }

        // GET: Alumnos/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var alumno = await _context.Alumnos
                .Include(a => a.NivelActual)
                .Include(a => a.RelPadreAlumnos)
                    .ThenInclude(r => r.Padre)
                .Include(a => a.HistorialNiveles)
                    .ThenInclude(h => h.Nivel)
                .FirstOrDefaultAsync(m => m.IdAlumno == id && m.Estado);

            if (alumno == null)
            {
                return NotFound();
            }

            // Registrar consulta en bitácora
            var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "0");
            await _bitacoraService.RegistrarConsultaAsync(userId, $"Consulta de detalles del Alumno: {alumno.NombreCompleto}");

            return View(alumno);
        }

        // GET: Alumnos/Create
        public async Task<IActionResult> Create()
        {
            ViewBag.NivelesEducativos = await _context.NivelesEducativos
                .Where(n => n.Estado)
                .OrderBy(n => n.NombreNivel)
                .ToListAsync();
            return View();
        }

        // POST: Alumnos/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Carnet,NombreCompleto,FechaNacimiento,IdNivelActual")] Alumno alumno)
        {
            if (ModelState.IsValid)
            {
                // Verificar que el carnet no exista
                var carnetExiste = await _context.Alumnos.AnyAsync(a => a.Carnet == alumno.Carnet && a.Estado);
                if (carnetExiste)
                {
                    ModelState.AddModelError("Carnet", "Ya existe un alumno con este carnet");
                    ViewBag.NivelesEducativos = await _context.NivelesEducativos
                        .Where(n => n.Estado)
                        .OrderBy(n => n.NombreNivel)
                        .ToListAsync();
                    return View(alumno);
                }

                alumno.FechaRegistro = DateTime.Now;
                alumno.Estado = true;

                _context.Add(alumno);
                await _context.SaveChangesAsync();

                // Registrar consulta en bitácora
                var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "0");
                await _bitacoraService.RegistrarConsultaAsync(userId, $"Creación de nuevo Alumno: {alumno.NombreCompleto}");

                TempData["SuccessMessage"] = "Alumno creado exitosamente";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.NivelesEducativos = await _context.NivelesEducativos
                .Where(n => n.Estado)
                .OrderBy(n => n.NombreNivel)
                .ToListAsync();
            return View(alumno);
        }

        // GET: Alumnos/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var alumno = await _context.Alumnos.FindAsync(id);
            if (alumno == null || !alumno.Estado)
            {
                return NotFound();
            }

            ViewBag.NivelesEducativos = await _context.NivelesEducativos
                .Where(n => n.Estado)
                .OrderBy(n => n.NombreNivel)
                .ToListAsync();

            return View(alumno);
        }

        // POST: Alumnos/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdAlumno,Carnet,NombreCompleto,FechaNacimiento,IdNivelActual,FechaRegistro,Estado")] Alumno alumno)
        {
            if (id != alumno.IdAlumno)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // Verificar que el carnet no exista en otro alumno
                    var carnetExiste = await _context.Alumnos.AnyAsync(a => a.Carnet == alumno.Carnet && a.IdAlumno != alumno.IdAlumno && a.Estado);
                    if (carnetExiste)
                    {
                        ModelState.AddModelError("Carnet", "Ya existe otro alumno con este carnet");
                        ViewBag.NivelesEducativos = await _context.NivelesEducativos
                            .Where(n => n.Estado)
                            .OrderBy(n => n.NombreNivel)
                            .ToListAsync();
                        return View(alumno);
                    }

                    _context.Update(alumno);
                    await _context.SaveChangesAsync();

                    // Registrar consulta en bitácora
                    var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "0");
                    await _bitacoraService.RegistrarConsultaAsync(userId, $"Edición del Alumno: {alumno.NombreCompleto}");
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AlumnoExists(alumno.IdAlumno))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                TempData["SuccessMessage"] = "Alumno actualizado exitosamente";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.NivelesEducativos = await _context.NivelesEducativos
                .Where(n => n.Estado)
                .OrderBy(n => n.NombreNivel)
                .ToListAsync();
            return View(alumno);
        }

        // GET: Alumnos/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var alumno = await _context.Alumnos
                .Include(a => a.NivelActual)
                .Include(a => a.RelPadreAlumnos)
                    .ThenInclude(r => r.Padre)
                .FirstOrDefaultAsync(m => m.IdAlumno == id && m.Estado);

            if (alumno == null)
            {
                return NotFound();
            }

            return View(alumno);
        }

        // POST: Alumnos/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var alumno = await _context.Alumnos.FindAsync(id);
            if (alumno != null)
            {
                alumno.Estado = false; // Soft delete
                _context.Update(alumno);
                await _context.SaveChangesAsync();

                // Registrar consulta en bitácora
                var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "0");
                await _bitacoraService.RegistrarConsultaAsync(userId, $"Eliminación del Alumno: {alumno.NombreCompleto}");
            }

            TempData["SuccessMessage"] = "Alumno eliminado exitosamente";
            return RedirectToAction(nameof(Index));
        }

        private bool AlumnoExists(int id)
        {
            return _context.Alumnos.Any(e => e.IdAlumno == id && e.Estado);
        }

        // GET: Alumnos/SinPadres
        public async Task<IActionResult> SinPadres()
        {
            // Registrar consulta en bitácora
            var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "0");
            await _bitacoraService.RegistrarConsultaAsync(userId, "Consulta de Alumnos sin Padres");

            var alumnosSinPadres = await _validacionAlumnoService.ObtenerAlumnosSinPadresAsync();
            return View(alumnosSinPadres);
        }

        // GET: Alumnos/AsignarPadres/5
        public async Task<IActionResult> AsignarPadres(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var alumno = await _context.Alumnos
                .Include(a => a.NivelActual)
                .Include(a => a.RelPadreAlumnos.Where(r => r.Estado))
                    .ThenInclude(r => r.Padre)
                .FirstOrDefaultAsync(m => m.IdAlumno == id && m.Estado);

            if (alumno == null)
            {
                return NotFound();
            }

            ViewBag.Padres = await _context.Padres
                .Where(p => p.Estado)
                .OrderBy(p => p.NombreCompleto)
                .ToListAsync();

            ViewBag.TiposRelacion = new List<string> { "Padre", "Madre", "Tutor", "Encargado" };

            return View(alumno);
        }

        // POST: Alumnos/AsignarPadres/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AsignarPadres(int id, List<int> idsPadres, List<string> tiposRelacion)
        {
            var alumno = await _context.Alumnos.FindAsync(id);
            if (alumno == null || !alumno.Estado)
            {
                return NotFound();
            }

            if (idsPadres == null || !idsPadres.Any())
            {
                TempData["ErrorMessage"] = "Debe seleccionar al menos un padre o tutor";
                return RedirectToAction(nameof(AsignarPadres), new { id });
            }

            try
            {
                var resultado = await _validacionAlumnoService.CrearRelacionesPadresAsync(id, idsPadres, tiposRelacion);
                
                // Registrar consulta en bitácora
                var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "0");
                await _bitacoraService.RegistrarConsultaAsync(userId, $"Asignación de padres al alumno: {alumno.NombreCompleto}");

                TempData["SuccessMessage"] = $"Padres asignados exitosamente: {resultado}";
                return RedirectToAction(nameof(Details), new { id });
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error al asignar padres: {ex.Message}";
                return RedirectToAction(nameof(AsignarPadres), new { id });
            }
        }
    }
}
