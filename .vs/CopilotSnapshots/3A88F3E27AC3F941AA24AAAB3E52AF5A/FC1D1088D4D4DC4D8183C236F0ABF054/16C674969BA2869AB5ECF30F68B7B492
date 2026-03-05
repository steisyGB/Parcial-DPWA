using DPWA_P1.Helpers;
using DPWA_P1.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DPWA_P1.Controllers
{
    public class EnviosController : Controller
    {
        private readonly AppDbContext _db;
        public EnviosController(AppDbContext db) => _db = db;

        public async Task<IActionResult> Index(string? q)
        {
            var guard = AdminGuard.RequireAdmin(this);
            if (guard != null) return guard;

            q = (q ?? "").Trim();

            var query = _db.Envios
                .AsNoTracking()
                .Include(e => e.Cliente)
                .Include(e => e.Destinatario)
                .Include(e => e.EstadoEnvio)
                .Include(e => e.SucursalDestino).ThenInclude(s => s.Departamento)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(q))
            {
                query = query.Where(e =>
                    e.CodigoSeguimiento.Contains(q) ||
                    e.Cliente.Nombre.Contains(q) ||
                    e.Destinatario.Nombre.Contains(q));
            }

            var list = await query.OrderByDescending(e => e.FechaEnvio).Take(200).ToListAsync();
            return View(list);
        }

        public async Task<IActionResult> Details(int id)
        {
            var guard = AdminGuard.RequireAdmin(this);
            if (guard != null) return guard;

            var envio = await _db.Envios
                .AsNoTracking()
                .Include(e => e.Cliente)
                .Include(e => e.Destinatario)
                .Include(e => e.EstadoEnvio)
                .Include(e => e.SucursalOrigen)
                .Include(e => e.SucursalDestino).ThenInclude(s => s.Departamento)
                .FirstOrDefaultAsync(e => e.EnvioId == id);

            if (envio == null) return NotFound();
            return View(envio);
        }

        [HttpGet]
        public async Task<IActionResult> CambiarEstado(int id)
        {
            var guard = AdminGuard.RequireAdmin(this);
            if (guard != null) return guard;

            var envio = await _db.Envios
                .Include(e => e.Cliente)
                .Include(e => e.Destinatario)
                .Include(e => e.EstadoEnvio)
                .FirstOrDefaultAsync(e => e.EnvioId == id);

            if (envio == null) return NotFound();

            ViewBag.Estados = await _db.EstadosEnvio.AsNoTracking().OrderBy(x => x.EstadoId).ToListAsync();
            return View(envio);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CambiarEstado(int envioId, int nuevoEstadoId, string? observacion)
        {
            var guard = AdminGuard.RequireAdmin(this);
            if (guard != null) return guard;

            var envio = await _db.Envios.FirstOrDefaultAsync(e => e.EnvioId == envioId);
            if (envio == null) return NotFound();

            envio.EstadoId = nuevoEstadoId;

            _db.HistorialEstadosEnvio.Add(new HistorialEstadoEnvio
            {
                EnvioId = envioId,
                EstadoId = nuevoEstadoId,
                FechaCambio = DateTime.Now,
                Observacion = observacion ?? "",
                UsuarioId = HttpContext.Session.GetInt32("UserId")
            });

            await _db.SaveChangesAsync();
            return RedirectToAction("Index", "Panel");
        }
    }
}