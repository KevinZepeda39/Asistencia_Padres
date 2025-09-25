using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;
using WebApplication1.Services;

namespace WebApplication1.Controllers
{
    [Authorize]
    public class RelacionesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IBitacoraService _bitacoraService;

        public RelacionesController(ApplicationDbContext context, IBitacoraService bitacoraService)
        {
            _context = context;
            _bitacoraService = bitacoraService;
        }

        // GET: Relaciones
        public async Task<IActionResult> Index()
        {
            // Registrar consulta en bitácora
            var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "0");
            await _bitacoraService.RegistrarConsultaAsync(userId, "Consulta de relaciones Padres-Alumnos");

            var relaciones = await _context.RelPadreAlumnos
                .Where(r => r.Estado)
                .Include(r => r.Padre)
                .Include(r => r.Alumno)
                    .ThenInclude(a => a.NivelActual)
                .OrderBy(r => r.Padre.NombreCompleto)
                .ThenBy(r => r.Alumno.NombreCompleto)
                .ToListAsync();

            return View(relaciones);
        }

        // GET: Relaciones/Create
        public async Task<IActionResult> Create()
        {
            ViewBag.Padres = await _context.Padres
                .Where(p => p.Estado)
                .OrderBy(p => p.NombreCompleto)
                .ToListAsync();

            ViewBag.Alumnos = await _context.Alumnos
                .Where(a => a.Estado)
                .Include(a => a.NivelActual)
                .OrderBy(a => a.NombreCompleto)
                .ToListAsync();

            return View();
        }

        // POST: Relaciones/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdPadre,IdAlumno,TipoRelacion")] RelPadreAlumno relacion)
        {
            if (ModelState.IsValid)
            {
                // Verificar que la relación no exista
                var relacionExiste = await _context.RelPadreAlumnos
                    .AnyAsync(r => r.IdPadre == relacion.IdPadre && r.IdAlumno == relacion.IdAlumno && r.Estado);

                if (relacionExiste)
                {
                    ModelState.AddModelError("", "Ya existe una relación activa entre este padre y este alumno");
                    ViewBag.Padres = await _context.Padres
                        .Where(p => p.Estado)
                        .OrderBy(p => p.NombreCompleto)
                        .ToListAsync();

                    ViewBag.Alumnos = await _context.Alumnos
                        .Where(a => a.Estado)
                        .Include(a => a.NivelActual)
                        .OrderBy(a => a.NombreCompleto)
                        .ToListAsync();

                    return View(relacion);
                }

                relacion.FechaRegistro = DateTime.Now;
                relacion.Estado = true;

                _context.Add(relacion);
                await _context.SaveChangesAsync();

                // Registrar consulta en bitácora
                var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "0");
                var padre = await _context.Padres.FindAsync(relacion.IdPadre);
                var alumno = await _context.Alumnos.FindAsync(relacion.IdAlumno);
                await _bitacoraService.RegistrarConsultaAsync(userId, $"Creación de relación: {padre?.NombreCompleto} - {alumno?.NombreCompleto}");

                TempData["SuccessMessage"] = "Relación creada exitosamente";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Padres = await _context.Padres
                .Where(p => p.Estado)
                .OrderBy(p => p.NombreCompleto)
                .ToListAsync();

            ViewBag.Alumnos = await _context.Alumnos
                .Where(a => a.Estado)
                .Include(a => a.NivelActual)
                .OrderBy(a => a.NombreCompleto)
                .ToListAsync();

            return View(relacion);
        }

        // GET: Relaciones/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var relacion = await _context.RelPadreAlumnos
                .Include(r => r.Padre)
                .Include(r => r.Alumno)
                    .ThenInclude(a => a.NivelActual)
                .FirstOrDefaultAsync(m => m.IdRelacion == id && m.Estado);

            if (relacion == null)
            {
                return NotFound();
            }

            return View(relacion);
        }

        // POST: Relaciones/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdRelacion,IdPadre,IdAlumno,TipoRelacion,FechaRegistro,Estado")] RelPadreAlumno relacion)
        {
            if (id != relacion.IdRelacion)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // Verificar que no exista otra relación activa entre el mismo padre y alumno
                    var relacionExiste = await _context.RelPadreAlumnos
                        .AnyAsync(r => r.IdPadre == relacion.IdPadre && 
                                      r.IdAlumno == relacion.IdAlumno && 
                                      r.IdRelacion != relacion.IdRelacion && 
                                      r.Estado);

                    if (relacionExiste)
                    {
                        ModelState.AddModelError("", "Ya existe una relación activa entre este padre y este alumno");
                        return View(relacion);
                    }

                    _context.Update(relacion);
                    await _context.SaveChangesAsync();

                    // Registrar consulta en bitácora
                    var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "0");
                    var padre = await _context.Padres.FindAsync(relacion.IdPadre);
                    var alumno = await _context.Alumnos.FindAsync(relacion.IdAlumno);
                    await _bitacoraService.RegistrarConsultaAsync(userId, $"Edición de relación: {padre?.NombreCompleto} - {alumno?.NombreCompleto}");
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!RelacionExists(relacion.IdRelacion))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                TempData["SuccessMessage"] = "Relación actualizada exitosamente";
                return RedirectToAction(nameof(Index));
            }
            return View(relacion);
        }

        // GET: Relaciones/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var relacion = await _context.RelPadreAlumnos
                .Include(r => r.Padre)
                .Include(r => r.Alumno)
                    .ThenInclude(a => a.NivelActual)
                .FirstOrDefaultAsync(m => m.IdRelacion == id && m.Estado);

            if (relacion == null)
            {
                return NotFound();
            }

            return View(relacion);
        }

        // POST: Relaciones/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var relacion = await _context.RelPadreAlumnos.FindAsync(id);
            if (relacion != null)
            {
                relacion.Estado = false; // Soft delete
                _context.Update(relacion);
                await _context.SaveChangesAsync();

                // Registrar consulta en bitácora
                var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "0");
                var padre = await _context.Padres.FindAsync(relacion.IdPadre);
                var alumno = await _context.Alumnos.FindAsync(relacion.IdAlumno);
                await _bitacoraService.RegistrarConsultaAsync(userId, $"Eliminación de relación: {padre?.NombreCompleto} - {alumno?.NombreCompleto}");
            }

            TempData["SuccessMessage"] = "Relación eliminada exitosamente";
            return RedirectToAction(nameof(Index));
        }

        private bool RelacionExists(int id)
        {
            return _context.RelPadreAlumnos.Any(e => e.IdRelacion == id && e.Estado);
        }
    }
}
