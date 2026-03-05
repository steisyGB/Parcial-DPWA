using Microsoft.AspNetCore.Mvc;

namespace DPWA_P1.Helpers
{
    public static class AdminGuard
    {
        public static IActionResult? RequireAdmin(Controller c)
        {
            var userId = c.HttpContext.Session.GetInt32("UserId");
            var role = c.HttpContext.Session.GetString("Role");

            if (userId == null) return c.RedirectToAction("Login", "Auth");
            if (role != "Administrador") return c.RedirectToAction("Denied", "Auth");
            return null;
        }
    }
}