using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DPWA_P1.Controllers
{
    public class AuthController : Controller
    {
        private readonly AppDbContext _db;

        public AuthController(AppDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public IActionResult Login()
        {
            // Si ya está logueado, mándalo al panel
            if (HttpContext.Session.GetInt32("UserId") != null)
                return RedirectToAction("Index", "Panel");

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string email, string password)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                ViewBag.Error = "Completa correo y contraseña.";
                return View();
            }

            // ⚠️ Aquí comparamos en texto plano porque tú dijiste que ya lo guardaste en SQL
            var user = await _db.Usuarios
                .Include(u => u.Rol)
                .FirstOrDefaultAsync(u =>
                    u.Email == email &&
                    u.PasswordHash == password &&   // <-- tu campo (aunque se llame PasswordHash)
                    u.Activo == true);

            if (user == null)
            {
                ViewBag.Error = "Correo o contraseña incorrectos.";
                return View();
            }

            // Guardar sesión
            HttpContext.Session.SetInt32("UserId", user.UsuarioId);
            HttpContext.Session.SetString("UserName", user.NombreCompleto ?? "");
            HttpContext.Session.SetString("Role", user.Rol?.Nombre ?? "");

            return RedirectToAction("Index", "Panel");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

        public IActionResult Denied() => Content("Acceso denegado");
    }
}
