using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;
using WebApplication1.Services;

namespace WebApplication1.Controllers
{
    [Authorize]
    public class PadresController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IBitacoraService _bitacoraService;

        public PadresController(ApplicationDbContext context, IBitacoraService bitacoraService)
        {
            _context = context;
            _bitacoraService = bitacoraService;
        }

        // GET: Padres
        public async Task<IActionResult> Index()
        {
            // Registrar consulta en bitácora
            var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "0");
            await _bitacoraService.RegistrarConsultaAsync(userId, "Consulta de lista de Padres");

            var padres = await _context.Padres
                .Where(p => p.Estado)
                .Include(p => p.RelPadreAlumnos)
                    .ThenInclude(r => r.Alumno)
                .OrderBy(p => p.NombreCompleto)
                .ToListAsync();

            return View(padres);
        }

        // GET: Padres/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var padre = await _context.Padres
                .Include(p => p.RelPadreAlumnos)
                    .ThenInclude(r => r.Alumno)
                        .ThenInclude(a => a.NivelActual)
                .Include(p => p.Asistencias)
                    .ThenInclude(a => a.Evento)
                .Include(p => p.Asistencias)
                    .ThenInclude(a => a.Alumno)
                .FirstOrDefaultAsync(m => m.IdPadre == id && m.Estado);

            if (padre == null)
            {
                return NotFound();
            }

            // Registrar consulta en bitácora
            var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "0");
            await _bitacoraService.RegistrarConsultaAsync(userId, $"Consulta de detalles del Padre: {padre.NombreCompleto}");

            return View(padre);
        }

        // GET: Padres/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Padres/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("NombreCompleto,DUI,DocumentoIdentidad,Telefono,Correo")] Padre padre)
        {
            if (ModelState.IsValid)
            {
                padre.FechaRegistro = DateTime.Now;
                padre.Estado = true;

                _context.Add(padre);
                await _context.SaveChangesAsync();

                // Registrar consulta en bitácora
                var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "0");
                await _bitacoraService.RegistrarConsultaAsync(userId, $"Creación de nuevo Padre: {padre.NombreCompleto}");

                TempData["SuccessMessage"] = "Padre creado exitosamente";
                return RedirectToAction(nameof(Index));
            }
            return View(padre);
        }

        // GET: Padres/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var padre = await _context.Padres.FindAsync(id);
            if (padre == null || !padre.Estado)
            {
                return NotFound();
            }
            return View(padre);
        }

        // POST: Padres/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdPadre,NombreCompleto,DUI,DocumentoIdentidad,Telefono,Correo,FechaRegistro,Estado")] Padre padre)
        {
            if (id != padre.IdPadre)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(padre);
                    await _context.SaveChangesAsync();

                    // Registrar consulta en bitácora
                    var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "0");
                    await _bitacoraService.RegistrarConsultaAsync(userId, $"Edición del Padre: {padre.NombreCompleto}");
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PadreExists(padre.IdPadre))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                TempData["SuccessMessage"] = "Padre actualizado exitosamente";
                return RedirectToAction(nameof(Index));
            }
            return View(padre);
        }

        // GET: Padres/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var padre = await _context.Padres
                .Include(p => p.RelPadreAlumnos)
                    .ThenInclude(r => r.Alumno)
                .FirstOrDefaultAsync(m => m.IdPadre == id && m.Estado);

            if (padre == null)
            {
                return NotFound();
            }

            return View(padre);
        }

        // POST: Padres/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var padre = await _context.Padres.FindAsync(id);
            if (padre != null)
            {
                padre.Estado = false; // Soft delete
                _context.Update(padre);
                await _context.SaveChangesAsync();

                // Registrar consulta en bitácora
                var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "0");
                await _bitacoraService.RegistrarConsultaAsync(userId, $"Eliminación del Padre: {padre.NombreCompleto}");
            }

            TempData["SuccessMessage"] = "Padre eliminado exitosamente";
            return RedirectToAction(nameof(Index));
        }

        private bool PadreExists(int id)
        {
            return _context.Padres.Any(e => e.IdPadre == id && e.Estado);
        }
    }
}
