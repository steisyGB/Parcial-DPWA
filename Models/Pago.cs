
using System;
using System.ComponentModel.DataAnnotations;

namespace DPWA_P1.Models
{
    public class Pago
    {
        [Key]
        public int PagoId { get; set; }

        [Required]
        public int EnvioId { get; set; }
        public Envio Envio { get; set; }

        [Required]
        public int MetodoPagoId { get; set; }
        public MetodoPago MetodoPago { get; set; }

        [Required]
        public int SucursalId { get; set; }
        public Sucursal Sucursal { get; set; }

        [Required]
        public decimal Monto { get; set; }

        // Comisión que se cobra/maneja por agencia/sucursal (requisito menciona comisiones)
        public decimal ComisionAgencia { get; set; } = 0m;

        public DateTime FechaPago { get; set; } = DateTime.Now;

        [Required, StringLength(30)]
        public string EstadoPago { get; set; } = "Pagado"; // Pagado | Pendiente | Revertido

        [StringLength(100)]
        public string Referencia { get; set; }
    }
}
