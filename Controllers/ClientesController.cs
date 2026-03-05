using DPWA_P1.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

public class ClientesController : Controller
{
    private readonly AppDbContext _db;
    public ClientesController(AppDbContext db) => _db = db;

    // =========================
    // LISTAR CLIENTES
    // =========================
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var guard = DPWA_P1.Helpers.AdminGuard.RequireAdmin(this);
        if (guard != null) return guard;

        var list = await _db.Clientes
            .AsNoTracking()
            .OrderByDescending(x => x.ClienteId)
            .ToListAsync();

        return View(list);
    }

    // =========================
    // CREAR CLIENTE
    // =========================
    // CREAR CLIENTE
    // =========================
    // =========================
    // CREAR CLIENTE
    // =========================
    [HttpGet]
    public IActionResult Create()
    {
        var guard = DPWA_P1.Helpers.AdminGuard.RequireAdmin(this);
        if (guard != null) return guard;

        return View(new Cliente());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Cliente c, string password)
    {
        var guard = DPWA_P1.Helpers.AdminGuard.RequireAdmin(this);
        if (guard != null) return guard;

        if (string.IsNullOrWhiteSpace(password))
        {
            ModelState.AddModelError("", "La contraseña es requerida.");
            return View(c);
        }

        // Ignorar validaciones de navegación Usuario
        var keysUsuario = ModelState.Keys
            .Where(k => k.StartsWith("Usuario", StringComparison.OrdinalIgnoreCase))
            .ToList();
        foreach (var k in keysUsuario) ModelState.Remove(k);
        ModelState.Remove("UsuarioId");

        if (!ModelState.IsValid)
            return View(c);

        var usuario = new Usuario
        {
            NombreCompleto = c.Nombre,
            Email = c.Email,
            PasswordHash = password,
            RolId = 2,
            Activo = true,
            FechaRegistro = DateTime.Now
        };

        // Vincular el usuario a cliente para que EF inserte ambos en un solo SaveChanges.
        c.Usuario = usuario;
        _db.Clientes.Add(c);

        // Aumentar timeout localmente para esta operación (opcional mientras investigas).
        _db.Database.SetCommandTimeout(60);

        try
        {
            // Una sola llamada a la BD para insertar Usuario + Cliente
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            // Mostrar error amigable y permitir reintento; registrar detalles en logs si existe logger.
            ModelState.AddModelError("", "Error al guardar en la base de datos. Inténtalo otra vez.");
            // opcional: ModelState.AddModelError("", ex.InnerException?.Message ?? ex.Message);
            return View(c);
        }

        TempData["Ok"] = "Cliente creado con acceso.";
        return RedirectToAction(nameof(Index));
    }

    // =========================
    // EDITAR CLIENTE
    // =========================
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var guard = DPWA_P1.Helpers.AdminGuard.RequireAdmin(this);
        if (guard != null) return guard;

        var cliente = await _db.Clientes.FirstOrDefaultAsync(c => c.ClienteId == id);
        if (cliente == null) return NotFound();

        return View(cliente);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Cliente form)
    {
        var guard = DPWA_P1.Helpers.AdminGuard.RequireAdmin(this);
        if (guard != null) return guard;

        if (id != form.ClienteId)
            return BadRequest("Id no coincide.");

        var cliente = await _db.Clientes.FirstOrDefaultAsync(c => c.ClienteId == id);
        if (cliente == null) return NotFound();

        cliente.Nombre = form.Nombre;
        cliente.Telefono = form.Telefono;
        cliente.Email = form.Email;
        cliente.Direccion = form.Direccion;

        await _db.SaveChangesAsync();

        TempData["Ok"] = "Cliente actualizado.";
        return RedirectToAction(nameof(Index));
    }

    // =========================
    // ELIMINAR CLIENTE (GET Confirmación)
    // =========================
    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var guard = DPWA_P1.Helpers.AdminGuard.RequireAdmin(this);
        if (guard != null) return guard;

        var cliente = await _db.Clientes.AsNoTracking().FirstOrDefaultAsync(c => c.ClienteId == id);
        if (cliente == null) return NotFound();

        return View(cliente);
    }

    // =========================
    // ELIMINAR CLIENTE (POST REAL EN CASCADA)
    // Ruta: POST /Clientes/Delete/{id}
    // =========================
    [HttpPost]
    [ValidateAntiForgeryToken]
    [ActionName("Delete")]
    public async Task<IActionResult> DeletePost(int id)
    {
        var guard = DPWA_P1.Helpers.AdminGuard.RequireAdmin(this);
        if (guard != null) return guard;

        var cliente = await _db.Clientes.FindAsync(id);
        if (cliente == null) return NotFound();

        // 1) Destinatarios del cliente (borrado en batch)
        await _db.Destinatarios
            .Where(d => d.ClienteId == id)
            .ExecuteDeleteAsync();

        // 2) Envios del cliente + hijos en batch
        var envioIds = await _db.Envios
            .Where(e => e.ClienteId == id)
            .Select(e => e.EnvioId)
            .ToListAsync();

        if (envioIds.Any())
        {
            await _db.Paquetes
                .Where(p => envioIds.Contains(p.EnvioId))
                .ExecuteDeleteAsync();

            await _db.Pagos
                .Where(p => envioIds.Contains(p.EnvioId))
                .ExecuteDeleteAsync();

            await _db.HistorialEstadosEnvio
                .Where(h => envioIds.Contains(h.EnvioId))
                .ExecuteDeleteAsync();

            // borrar envíos en batch
            await _db.Envios
                .Where(e => envioIds.Contains(e.EnvioId))
                .ExecuteDeleteAsync();
        }

        // 3) Cliente (padre)
        _db.Clientes.Remove(cliente);
        await _db.SaveChangesAsync();

        TempData["Ok"] = "Cliente eliminado (con sus registros relacionados).";
        return RedirectToAction(nameof(Index));
    }
}