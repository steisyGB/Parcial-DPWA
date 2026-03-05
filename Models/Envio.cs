using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;


namespace DPWA_P1.Models
{
    public class Envio
    {
        [Key]
        public int EnvioId { get; set; }

        [Required]
        public int ClienteId { get; set; }
        public Cliente Cliente { get; set; }

        [Required]
        public int DestinatarioId { get; set; }
        public Destinatario Destinatario { get; set; }

        [Required]
        public int EstadoId { get; set; }
        public EstadoEnvio EstadoEnvio { get; set; }

        [Required]
        public int SucursalOrigenId { get; set; }
        public Sucursal SucursalOrigen { get; set; }

        [Required]
        public int SucursalDestinoId { get; set; }
        public Sucursal SucursalDestino { get; set; }

        [Required]
        public DateTime FechaEnvio { get; set; } = DateTime.Now;

        public DateTime? FechaEntregaEstimada { get; set; }
        public DateTime? FechaEntregaReal { get; set; }

        [Required]
        public decimal Costo { get; set; }

        [Required, StringLength(30)]
        public string CodigoSeguimiento { get; set; }

        [StringLength(250)]
        public string Comentarios { get; set; }

        public ICollection<Paquete> Paquetes { get; set; } = new List<Paquete>();
        public ICollection<HistorialEstadoEnvio> HistorialEstados { get; set; } = new List<HistorialEstadoEnvio>();
        public ICollection<Pago> Pagos { get; set; } = new List<Pago>();
    }
}
