using DPWA_P1.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DPWA_P1.Controllers
{
    public class PanelController : Controller
    {
        private readonly AppDbContext _db;

        public PanelController(AppDbContext db)
        {
            _db = db;
        }

        private bool IsAdmin()
            => HttpContext.Session.GetString("Role") == "Administrador";

        private bool IsLogged()
            => HttpContext.Session.GetInt32("UserId") != null;

        [HttpGet]
        public async Task<IActionResult> Index(string? q)
        {
            if (!IsLogged()) return RedirectToAction("Login", "Auth");
            if (!IsAdmin()) return RedirectToAction("Denied", "Auth");

            q = (q ?? "").Trim();

            // Base query (incluye relaciones necesarias para dashboard)
            var baseQuery = _db.Envios
                .AsNoTracking()
                .Include(e => e.Cliente)
                .Include(e => e.Destinatario)
                .Include(e => e.EstadoEnvio)
                .Include(e => e.SucursalDestino)
                    .ThenInclude(s => s.Departamento)
                .AsQueryable();

            // Buscador (código, cliente, destinatario)
            if (!string.IsNullOrWhiteSpace(q))
            {
                baseQuery = baseQuery.Where(e =>
                    e.CodigoSeguimiento.Contains(q) ||
                    e.Cliente.Nombre.Contains(q) ||
                    e.Destinatario.Nombre.Contains(q));
            }

            // KPIs (sobre todo, sin filtro del buscador normalmente)
            var totalEnvios = await _db.Envios.CountAsync();

            var enTransito = await _db.Envios
                .Include(e => e.EstadoEnvio)
                .CountAsync(e => e.EstadoEnvio.NombreEstado == "En Ruta");

            var entregados = await _db.Envios
                .Include(e => e.EstadoEnvio)
                .CountAsync(e => e.EstadoEnvio.NombreEstado == "Entregado");

            // Pagos pendientes: si tu tabla Pagos tiene EstadoPago
            var pagosPendientesMonto = await _db.Pagos
                .Where(p => p.EstadoPago == "Pendiente")
                .SumAsync(p => (decimal?)p.Monto) ?? 0m;

            var pagosPendientesCantidad = await _db.Pagos
                .CountAsync(p => p.EstadoPago == "Pendiente");

            var totalFiltrado = await baseQuery.CountAsync();

            // Envíos recientes
            var enviosRecientes = await baseQuery
                .OrderByDescending(e => e.FechaEnvio)
                .Take(8)
                .Select(e => new EnvioRowVm
                {
                    EnvioId = e.EnvioId,
                    CodigoSeguimiento = e.CodigoSeguimiento,
                    Remitente = e.Cliente.Nombre,
                    Destinatario = e.Destinatario.Nombre,
                    Departamento = e.SucursalDestino.Departamento.Nombre,
                    Estado = e.EstadoEnvio.NombreEstado,
                    FechaEnvio = e.FechaEnvio,
                    Costo = e.Costo
                })
                .ToListAsync();

            // Estado del pago por envío: Pagado si existe pago "Pagado", si no Pendiente
            var envioIds = enviosRecientes.Select(x => x.EnvioId).ToList();

            var pagosMap = await _db.Pagos
                .AsNoTracking()
                .Where(p => envioIds.Contains(p.EnvioId))
                .GroupBy(p => p.EnvioId)
                .Select(g => new {
                    EnvioId = g.Key,
                    TienePagado = g.Any(x => x.EstadoPago == "Pagado")
                })
                .ToDictionaryAsync(x => x.EnvioId, x => x.TienePagado);

            foreach (var row in enviosRecientes)
            {
                row.PagoEstado = (pagosMap.TryGetValue(row.EnvioId, out var pagado) && pagado)
                    ? "Pagado"
                    : "Pendiente";
            }

            var vm = new AdminDashboardVm
            {
                Query = q,
                TotalEnvios = totalEnvios,
                EnTransito = enTransito,
                Entregados = entregados,
                PagosPendientesMonto = pagosPendientesMonto,
                PagosPendientesCantidad = pagosPendientesCantidad,
                TotalRegistros = totalFiltrado,
                Mostrando = enviosRecientes.Count,
                Envios = enviosRecientes
            };

            return View(vm);
        }

        [HttpPost]
        public IActionResult EjecutarConsulta()
        {
            using (var connection = _db.Database.GetDbConnection())
            {
                connection.Open();

                using (var command = connection.CreateCommand())
                {
                    command.CommandText = @"EXEC sp_who2;
                                             SELECT r.session_id, r.status, r.blocking_session_id, r.wait_type, r.command, r.cpu_time, r.total_elapsed_time
                                             FROM sys.dm_exec_requests r
                                             WHERE r.total_elapsed_time > 10000;";

                    using (var reader = command.ExecuteReader())
                    {
                        // Procesar los resultados aquí si es necesario
                    }
                }
            }

            return RedirectToAction("Index");
        }
    }
}