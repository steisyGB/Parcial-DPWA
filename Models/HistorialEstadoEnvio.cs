using System;
using System.ComponentModel.DataAnnotations;

namespace DPWA_P1.Models
{
    public class HistorialEstadoEnvio
    {
        [Key]
        public int HistorialEstadoEnvioId { get; set; }

        [Required]
        public int EnvioId { get; set; }
        public Envio Envio { get; set; }

        [Required]
        public int EstadoId { get; set; }
        public EstadoEnvio EstadoEnvio { get; set; }

        public DateTime FechaCambio { get; set; } = DateTime.Now;

        [StringLength(250)]
        public string Observacion { get; set; }

        public int? UsuarioId { get; set; }
        public Usuario Usuario { get; set; }
    }
}
