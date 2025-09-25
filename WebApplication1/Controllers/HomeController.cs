using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using WebApplication1.Data;
using WebApplication1.Models;
using WebApplication1.Services;

namespace WebApplication1.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IBitacoraService _bitacoraService;

        public HomeController(ApplicationDbContext context, IBitacoraService bitacoraService)
        {
            _context = context;
            _bitacoraService = bitacoraService;
        }

        public async Task<IActionResult> Index()
        {
            // Registrar consulta en bitácora
            var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "0");
            await _bitacoraService.RegistrarConsultaAsync(userId, "Acceso al Dashboard Principal");

            // Obtener estadísticas para el dashboard
            var estadisticas = new EstadisticasViewModel
            {
                TotalPadres = await _context.Padres.CountAsync(p => p.Estado),
                TotalAlumnos = await _context.Alumnos.CountAsync(a => a.Estado),
                TotalEventos = await _context.Eventos.CountAsync(),
                EventosProximos = await _context.Eventos.CountAsync(e => e.Fecha >= DateTime.Today && e.Estado == "Programado"),
                TotalAsistencias = await _context.Asistencias.CountAsync(),
                AsistenciasHoy = await _context.Asistencias.CountAsync(a => a.FechaRegistro.Date == DateTime.Today)
            };

            ViewBag.Estadisticas = estadisticas;

            // Obtener eventos próximos
            var eventosProximos = await _context.Eventos
                .Where(e => e.Fecha >= DateTime.Today && e.Estado == "Programado")
                .OrderBy(e => e.Fecha)
                .Take(5)
                .ToListAsync();

            ViewBag.EventosProximos = eventosProximos;

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}