using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;
using WebApplication1.Services;
using ClosedXML.Excel;
using System.IO;

namespace WebApplication1.Controllers
{
    [Authorize]
    public class ReportesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IBitacoraService _bitacoraService;

        public ReportesController(ApplicationDbContext context, IBitacoraService bitacoraService)
        {
            _context = context;
            _bitacoraService = bitacoraService;
        }

        // GET: Reportes
        public async Task<IActionResult> Index()
        {
            // Registrar consulta en bitácora
            var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "0");
            await _bitacoraService.RegistrarConsultaAsync(userId, "Acceso al módulo de Reportes");

            // Preparar datos para filtros
            ViewBag.Eventos = await _context.Eventos
                .OrderByDescending(e => e.Fecha)
                .ToListAsync();

            ViewBag.Secciones = await _context.NivelesEducativos
                .Where(n => n.Estado)
                .Select(n => n.Seccion)
                .Distinct()
                .OrderBy(s => s)
                .ToListAsync();

            return View();
        }

        // POST: Reportes/Generar
        [HttpPost]
        public async Task<IActionResult> Generar(ReporteFiltrosViewModel filtros)
        {
            // Registrar consulta en bitácora
            var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "0");
            await _bitacoraService.RegistrarConsultaAsync(userId, "Generación de reporte de asistencias");

            var query = _context.Asistencias
                .Include(a => a.Evento)
                .Include(a => a.Padre)
                .Include(a => a.Alumno)
                    .ThenInclude(a => a.NivelActual)
                .AsQueryable();

            // Aplicar filtros
            if (filtros.EventoId.HasValue)
            {
                query = query.Where(a => a.IdEvento == filtros.EventoId.Value);
            }

            if (filtros.FechaDesde.HasValue)
            {
                query = query.Where(a => a.FechaRegistro.Date >= filtros.FechaDesde.Value.Date);
            }

            if (filtros.FechaHasta.HasValue)
            {
                query = query.Where(a => a.FechaRegistro.Date <= filtros.FechaHasta.Value.Date);
            }

            if (!string.IsNullOrEmpty(filtros.Seccion))
            {
                query = query.Where(a => a.Alumno.NivelActual != null && a.Alumno.NivelActual.Seccion == filtros.Seccion);
            }

            if (!string.IsNullOrEmpty(filtros.Carnet))
            {
                query = query.Where(a => a.Alumno.Carnet.Contains(filtros.Carnet));
            }

            if (!string.IsNullOrEmpty(filtros.Nombre))
            {
                query = query.Where(a => a.Alumno.NombreCompleto.Contains(filtros.Nombre) || a.Padre.NombreCompleto.Contains(filtros.Nombre));
            }

            if (!string.IsNullOrEmpty(filtros.EstadoAsistencia))
            {
                query = query.Where(a => a.Estado == filtros.EstadoAsistencia);
            }

            var asistencias = await query
                .OrderByDescending(a => a.FechaRegistro)
                .ToListAsync();

            // Convertir a modelo de vista
            var reporteData = asistencias.Select(a => new ReporteAsistenciaViewModel
            {
                IdEvento = a.IdEvento,
                NombreEvento = a.Evento.NombreEvento,
                Fecha = a.Evento.Fecha,
                Lugar = a.Evento.Lugar ?? "",
                IdAlumno = a.IdAlumno,
                NombreAlumno = a.Alumno.NombreCompleto,
                Carnet = a.Alumno.Carnet,
                Seccion = a.Alumno.NivelActual?.Seccion ?? "Sin asignar",
                IdPadre = a.IdPadre,
                NombrePadre = a.Padre.NombreCompleto,
                TipoRelacion = a.Padre.RelPadreAlumnos.FirstOrDefault(r => r.IdAlumno == a.IdAlumno && r.IdPadre == a.IdPadre)?.TipoRelacion ?? "",
                EstadoAsistencia = a.Estado,
                Observaciones = a.Observaciones ?? "",
                FechaRegistro = a.FechaRegistro
            }).ToList();

            ViewBag.Filtros = filtros;
            ViewBag.TotalRegistros = reporteData.Count;

            return View("Resultado", reporteData);
        }

        // GET: Reportes/ExportarExcel
        public async Task<IActionResult> ExportarExcel(ReporteFiltrosViewModel filtros)
        {
            // Registrar consulta en bitácora
            var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "0");
            await _bitacoraService.RegistrarConsultaAsync(userId, "Exportación de reporte a Excel");

            var query = _context.Asistencias
                .Include(a => a.Evento)
                .Include(a => a.Padre)
                .Include(a => a.Alumno)
                    .ThenInclude(a => a.NivelActual)
                .AsQueryable();

            // Aplicar los mismos filtros que en Generar
            if (filtros.EventoId.HasValue)
            {
                query = query.Where(a => a.IdEvento == filtros.EventoId.Value);
            }

            if (filtros.FechaDesde.HasValue)
            {
                query = query.Where(a => a.FechaRegistro.Date >= filtros.FechaDesde.Value.Date);
            }

            if (filtros.FechaHasta.HasValue)
            {
                query = query.Where(a => a.FechaRegistro.Date <= filtros.FechaHasta.Value.Date);
            }

            if (!string.IsNullOrEmpty(filtros.Seccion))
            {
                query = query.Where(a => a.Alumno.NivelActual != null && a.Alumno.NivelActual.Seccion == filtros.Seccion);
            }

            if (!string.IsNullOrEmpty(filtros.Carnet))
            {
                query = query.Where(a => a.Alumno.Carnet.Contains(filtros.Carnet));
            }

            if (!string.IsNullOrEmpty(filtros.Nombre))
            {
                query = query.Where(a => a.Alumno.NombreCompleto.Contains(filtros.Nombre) || a.Padre.NombreCompleto.Contains(filtros.Nombre));
            }

            if (!string.IsNullOrEmpty(filtros.EstadoAsistencia))
            {
                query = query.Where(a => a.Estado == filtros.EstadoAsistencia);
            }

            var asistencias = await query
                .OrderByDescending(a => a.FechaRegistro)
                .ToListAsync();

            // Crear archivo Excel
            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Reporte de Asistencias");

            // Encabezados
            worksheet.Cell(1, 1).Value = "Evento";
            worksheet.Cell(1, 2).Value = "Fecha Evento";
            worksheet.Cell(1, 3).Value = "Lugar";
            worksheet.Cell(1, 4).Value = "Alumno";
            worksheet.Cell(1, 5).Value = "Carnet";
            worksheet.Cell(1, 6).Value = "Sección";
            worksheet.Cell(1, 7).Value = "Padre/Tutor";
            worksheet.Cell(1, 8).Value = "Tipo Relación";
            worksheet.Cell(1, 9).Value = "Estado Asistencia";
            worksheet.Cell(1, 10).Value = "Observaciones";
            worksheet.Cell(1, 11).Value = "Fecha Registro";

            // Datos
            int row = 2;
            foreach (var asistencia in asistencias)
            {
                worksheet.Cell(row, 1).Value = asistencia.Evento.NombreEvento;
                worksheet.Cell(row, 2).Value = asistencia.Evento.Fecha.ToString("dd/MM/yyyy");
                worksheet.Cell(row, 3).Value = asistencia.Evento.Lugar ?? "";
                worksheet.Cell(row, 4).Value = asistencia.Alumno.NombreCompleto;
                worksheet.Cell(row, 5).Value = asistencia.Alumno.Carnet;
                worksheet.Cell(row, 6).Value = asistencia.Alumno.NivelActual?.Seccion ?? "Sin asignar";
                worksheet.Cell(row, 7).Value = asistencia.Padre.NombreCompleto;
                
                var relacion = asistencia.Padre.RelPadreAlumnos.FirstOrDefault(r => r.IdAlumno == asistencia.IdAlumno && r.IdPadre == asistencia.IdPadre);
                worksheet.Cell(row, 8).Value = relacion?.TipoRelacion ?? "";
                worksheet.Cell(row, 9).Value = asistencia.Estado;
                worksheet.Cell(row, 10).Value = asistencia.Observaciones ?? "";
                worksheet.Cell(row, 11).Value = asistencia.FechaRegistro.ToString("dd/MM/yyyy HH:mm");
                
                row++;
            }

            // Formatear encabezados
            var headerRange = worksheet.Range(1, 1, 1, 11);
            headerRange.Style.Font.Bold = true;
            headerRange.Style.Fill.BackgroundColor = XLColor.LightGray;

            // Autoajustar columnas
            worksheet.Columns().AdjustToContents();

            // Generar nombre de archivo
            var fileName = $"Reporte_Asistencias_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            var content = stream.ToArray();

            return File(content, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }

        // GET: Reportes/Estadisticas
        public async Task<IActionResult> Estadisticas()
        {
            // Registrar consulta en bitácora
            var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "0");
            await _bitacoraService.RegistrarConsultaAsync(userId, "Consulta de estadísticas de asistencias");

            // Estadísticas generales
            var totalAsistencias = await _context.Asistencias.CountAsync();
            var asistenciasPresentes = await _context.Asistencias.CountAsync(a => a.Estado == "Presente");
            var asistenciasAusentes = await _context.Asistencias.CountAsync(a => a.Estado == "Ausente");
            var asistenciasJustificadas = await _context.Asistencias.CountAsync(a => a.Estado == "Justificado");

            // Estadísticas por evento
            var estadisticasPorEvento = await _context.Asistencias
                .Include(a => a.Evento)
                .GroupBy(a => new { a.IdEvento, a.Evento.NombreEvento, a.Evento.Fecha })
                .Select(g => new EstadisticaEventoViewModel
                {
                    Evento = g.Key.NombreEvento,
                    Fecha = g.Key.Fecha,
                    Total = g.Count(),
                    Presentes = g.Count(a => a.Estado == "Presente"),
                    Ausentes = g.Count(a => a.Estado == "Ausente"),
                    Justificados = g.Count(a => a.Estado == "Justificado"),
                    PorcentajeAsistencia = g.Count() > 0 ? (double)g.Count(a => a.Estado == "Presente") / g.Count() * 100 : 0
                })
                .OrderByDescending(e => e.Fecha)
                .ToListAsync();

            // Estadísticas por sección
            var estadisticasPorSeccion = await _context.Asistencias
                .Include(a => a.Alumno)
                    .ThenInclude(a => a.NivelActual)
                .Where(a => a.Alumno.NivelActual != null)
                .GroupBy(a => a.Alumno.NivelActual.Seccion)
                .Select(g => new EstadisticaSeccionViewModel
                {
                    Seccion = g.Key,
                    Total = g.Count(),
                    Presentes = g.Count(a => a.Estado == "Presente"),
                    Ausentes = g.Count(a => a.Estado == "Ausente"),
                    Justificados = g.Count(a => a.Estado == "Justificado"),
                    PorcentajeAsistencia = g.Count() > 0 ? (double)g.Count(a => a.Estado == "Presente") / g.Count() * 100 : 0
                })
                .OrderBy(s => s.Seccion)
                .ToListAsync();

            ViewBag.TotalAsistencias = totalAsistencias;
            ViewBag.AsistenciasPresentes = asistenciasPresentes;
            ViewBag.AsistenciasAusentes = asistenciasAusentes;
            ViewBag.AsistenciasJustificadas = asistenciasJustificadas;
            ViewBag.PorcentajeGeneralAsistencia = totalAsistencias > 0 ? (double)asistenciasPresentes / totalAsistencias * 100 : 0;
            ViewBag.EstadisticasPorEvento = estadisticasPorEvento;
            ViewBag.EstadisticasPorSeccion = estadisticasPorSeccion;

            return View();
        }
    }

    // Modelo de vista para filtros de reporte
    public class ReporteFiltrosViewModel
    {
        public int? EventoId { get; set; }
        public DateTime? FechaDesde { get; set; }
        public DateTime? FechaHasta { get; set; }
        public string? Seccion { get; set; }
        public string? Carnet { get; set; }
        public string? Nombre { get; set; }
        public string? EstadoAsistencia { get; set; }
    }
}
