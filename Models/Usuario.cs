using System;
using System.ComponentModel.DataAnnotations;

namespace DPWA_P1.Models
{
    public class Usuario
    {
        [Key]
        public int UsuarioId { get; set; }

        [Required, StringLength(120)]
        public string NombreCompleto { get; set; }

        [Required, EmailAddress, StringLength(150)]
        public string Email { get; set; }

        // NOTA: Para proyecto académico puede servir; en producción usa ASP.NET Identity.
        [Required, StringLength(200)]
        public string PasswordHash { get; set; }

        [Required]
        public int RolId { get; set; }
        public Rol Rol { get; set; }

        public bool Activo { get; set; } = true;

        public DateTime FechaRegistro { get; set; } = DateTime.Now;
    }
}