using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace DPWA_P1.Models
{
    public class Cliente
    {
        [Key]
        public int ClienteId { get; set; }

        [Required, StringLength(200)]
        public string Nombre { get; set; }

        [Required, StringLength(30)]
        public string Telefono { get; set; }

        [Required, EmailAddress, StringLength(150)]
        public string Email { get; set; }

        [Required, StringLength(250)]
        public string Direccion { get; set; }

        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        // Si el cliente inicia sesión, lo ligas a Usuario:
        public int? UsuarioId { get; set; }
        public Usuario Usuario { get; set; }

        // Navegación
        public ICollection<Destinatario> Destinatarios { get; set; } = new List<Destinatario>();
        public ICollection<Envio> Envios { get; set; } = new List<Envio>();
    }
}
