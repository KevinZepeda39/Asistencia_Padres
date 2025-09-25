using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;
using WebApplication1.Services;

namespace WebApplication1.Controllers
{
    [Authorize]
    public class AsistenciasController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IBitacoraService _bitacoraService;

        public AsistenciasController(ApplicationDbContext context, IBitacoraService bitacoraService)
        {
            _context = context;
            _bitacoraService = bitacoraService;
        }

        // GET: Asistencias
        public async Task<IActionResult> Index(int? eventoId, string? filtroFecha, string? filtroSeccion, string? filtroCarnet, string? filtroNombre)
        {
            // Registrar consulta en bitácora
            var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "0");
            await _bitacoraService.RegistrarConsultaAsync(userId, "Consulta de lista de Asistencias");

            var query = _context.Asistencias
                .Include(a => a.Evento)
                .Include(a => a.Padre)
                .Include(a => a.Alumno)
                    .ThenInclude(a => a.NivelActual)
                .AsQueryable();

            // Aplicar filtros
            if (eventoId.HasValue)
            {
                query = query.Where(a => a.IdEvento == eventoId.Value);
            }

            if (!string.IsNullOrEmpty(filtroFecha) && DateTime.TryParse(filtroFecha, out DateTime fecha))
            {
                query = query.Where(a => a.FechaRegistro.Date == fecha.Date);
            }

            if (!string.IsNullOrEmpty(filtroSeccion))
            {
                query = query.Where(a => a.Alumno.NivelActual != null && a.Alumno.NivelActual.Seccion == filtroSeccion);
            }

            if (!string.IsNullOrEmpty(filtroCarnet))
            {
                query = query.Where(a => a.Alumno.Carnet.Contains(filtroCarnet));
            }

            if (!string.IsNullOrEmpty(filtroNombre))
            {
                query = query.Where(a => a.Alumno.NombreCompleto.Contains(filtroNombre) || a.Padre.NombreCompleto.Contains(filtroNombre));
            }

            var asistencias = await query
                .OrderByDescending(a => a.FechaRegistro)
                .ToListAsync();

            // Preparar datos para la vista
            ViewBag.Eventos = await _context.Eventos
                .OrderByDescending(e => e.Fecha)
                .ToListAsync();

            ViewBag.Secciones = await _context.NivelesEducativos
                .Where(n => n.Estado)
                .Select(n => n.Seccion)
                .Distinct()
                .OrderBy(s => s)
                .ToListAsync();

            ViewBag.FiltroEventoId = eventoId;
            ViewBag.FiltroFecha = filtroFecha;
            ViewBag.FiltroSeccion = filtroSeccion;
            ViewBag.FiltroCarnet = filtroCarnet;
            ViewBag.FiltroNombre = filtroNombre;

            return View(asistencias);
        }

        // GET: Asistencias/Registrar/5 (eventoId)
        public async Task<IActionResult> Registrar(int? eventoId)
        {
            if (eventoId == null)
            {
                return NotFound();
            }

            var evento = await _context.Eventos.FindAsync(eventoId);
            if (evento == null)
            {
                return NotFound();
            }

            // Obtener todos los alumnos con sus padres relacionados
            var alumnosConPadres = await _context.Alumnos
                .Where(a => a.Estado)
                .Include(a => a.RelPadreAlumnos.Where(r => r.Estado))
                    .ThenInclude(r => r.Padre)
                .Include(a => a.NivelActual)
                .ToListAsync();

            // Preparar datos para el registro rápido
            var registrosAsistencia = new List<RegistroAsistenciaViewModel>();

            foreach (var alumno in alumnosConPadres)
            {
                var registro = new RegistroAsistenciaViewModel
                {
                    IdAlumno = alumno.IdAlumno,
                    NombreAlumno = alumno.NombreCompleto,
                    Carnet = alumno.Carnet,
                    Seccion = alumno.NivelActual?.Seccion ?? "Sin asignar",
                    Padres = alumno.RelPadreAlumnos
                        .Where(r => r.Estado)
                        .Select(r => new PadreAsistenciaViewModel
                        {
                            IdPadre = r.IdPadre,
                            NombrePadre = r.Padre.NombreCompleto,
                            TipoRelacion = r.TipoRelacion,
                            AsistenciaPadre = "Ausente"
                        }).ToList()
                };

                // Verificar si ya existe registro de asistencia
                var asistenciasExistentes = await _context.Asistencias
                    .Where(a => a.IdEvento == eventoId && a.IdAlumno == alumno.IdAlumno)
                    .ToListAsync();

                foreach (var padre in registro.Padres)
                {
                    var asistenciaExistente = asistenciasExistentes.FirstOrDefault(a => a.IdPadre == padre.IdPadre);
                    if (asistenciaExistente != null)
                    {
                        padre.AsistenciaPadre = asistenciaExistente.Estado;
                        padre.Observaciones = asistenciaExistente.Observaciones;
                    }
                }

                registrosAsistencia.Add(registro);
            }

            ViewBag.Evento = evento;
            ViewBag.RegistrosAsistencia = registrosAsistencia;

            return View();
        }

        // POST: Asistencias/Registrar
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Registrar(int eventoId, List<RegistroAsistenciaViewModel> registros)
        {
            try
            {
                foreach (var registro in registros)
                {
                    foreach (var padre in registro.Padres)
                    {
                        var asistenciaExistente = await _context.Asistencias
                            .FirstOrDefaultAsync(a => a.IdEvento == eventoId && 
                                                     a.IdAlumno == registro.IdAlumno && 
                                                     a.IdPadre == padre.IdPadre);

                        if (asistenciaExistente != null)
                        {
                            // Actualizar asistencia existente
                            asistenciaExistente.Estado = padre.AsistenciaPadre;
                            asistenciaExistente.Observaciones = padre.Observaciones;
                            asistenciaExistente.FechaRegistro = DateTime.Now;
                            _context.Update(asistenciaExistente);
                        }
                        else
                        {
                            // Crear nueva asistencia
                            var nuevaAsistencia = new Asistencia
                            {
                                IdEvento = eventoId,
                                IdAlumno = registro.IdAlumno,
                                IdPadre = padre.IdPadre,
                                Estado = padre.AsistenciaPadre,
                                Observaciones = padre.Observaciones,
                                FechaRegistro = DateTime.Now
                            };
                            _context.Add(nuevaAsistencia);
                        }
                    }
                }

                await _context.SaveChangesAsync();

                // Registrar consulta en bitácora
                var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "0");
                await _bitacoraService.RegistrarConsultaAsync(userId, $"Registro masivo de asistencias para evento ID: {eventoId}");

                TempData["SuccessMessage"] = "Asistencias registradas exitosamente";
                return RedirectToAction("Details", "Eventos", new { id = eventoId });
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error al registrar las asistencias: " + ex.Message;
                return RedirectToAction("Registrar", new { eventoId });
            }
        }

        // GET: Asistencias/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var asistencia = await _context.Asistencias
                .Include(a => a.Evento)
                .Include(a => a.Padre)
                .Include(a => a.Alumno)
                    .ThenInclude(a => a.NivelActual)
                .FirstOrDefaultAsync(m => m.IdAsistencia == id);

            if (asistencia == null)
            {
                return NotFound();
            }

            // Registrar consulta en bitácora
            var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "0");
            await _bitacoraService.RegistrarConsultaAsync(userId, $"Consulta de detalles de Asistencia ID: {id}");

            return View(asistencia);
        }

        // GET: Asistencias/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var asistencia = await _context.Asistencias
                .Include(a => a.Evento)
                .Include(a => a.Padre)
                .Include(a => a.Alumno)
                .FirstOrDefaultAsync(m => m.IdAsistencia == id);

            if (asistencia == null)
            {
                return NotFound();
            }

            return View(asistencia);
        }

        // POST: Asistencias/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdAsistencia,IdEvento,IdPadre,IdAlumno,Estado,Observaciones")] Asistencia asistencia)
        {
            if (id != asistencia.IdAsistencia)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    asistencia.FechaRegistro = DateTime.Now;
                    _context.Update(asistencia);
                    await _context.SaveChangesAsync();

                    // Registrar consulta en bitácora
                    var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "0");
                    await _bitacoraService.RegistrarConsultaAsync(userId, $"Edición de Asistencia ID: {id}");
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AsistenciaExists(asistencia.IdAsistencia))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                TempData["SuccessMessage"] = "Asistencia actualizada exitosamente";
                return RedirectToAction(nameof(Index));
            }
            return View(asistencia);
        }

        // GET: Asistencias/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var asistencia = await _context.Asistencias
                .Include(a => a.Evento)
                .Include(a => a.Padre)
                .Include(a => a.Alumno)
                .FirstOrDefaultAsync(m => m.IdAsistencia == id);

            if (asistencia == null)
            {
                return NotFound();
            }

            return View(asistencia);
        }

        // POST: Asistencias/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var asistencia = await _context.Asistencias.FindAsync(id);
            if (asistencia != null)
            {
                _context.Asistencias.Remove(asistencia);
                await _context.SaveChangesAsync();

                // Registrar consulta en bitácora
                var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "0");
                await _bitacoraService.RegistrarConsultaAsync(userId, $"Eliminación de Asistencia ID: {id}");
            }

            TempData["SuccessMessage"] = "Asistencia eliminada exitosamente";
            return RedirectToAction(nameof(Index));
        }

        private bool AsistenciaExists(int id)
        {
            return _context.Asistencias.Any(e => e.IdAsistencia == id);
        }
    }

    // Modelos de vista para el registro de asistencias
    public class RegistroAsistenciaViewModel
    {
        public int IdAlumno { get; set; }
        public string NombreAlumno { get; set; } = string.Empty;
        public string Carnet { get; set; } = string.Empty;
        public string Seccion { get; set; } = string.Empty;
        public List<PadreAsistenciaViewModel> Padres { get; set; } = new List<PadreAsistenciaViewModel>();
    }

    public class PadreAsistenciaViewModel
    {
        public int IdPadre { get; set; }
        public string NombrePadre { get; set; } = string.Empty;
        public string TipoRelacion { get; set; } = string.Empty;
        public string AsistenciaPadre { get; set; } = "Ausente";
        public string? Observaciones { get; set; }
    }
}
