
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace DPWA_P1.Models
{
    public class MetodoPago
    {
        [Key]
        public int MetodoPagoId { get; set; }

        [Required, StringLength(50)]
        public string Nombre { get; set; } // Efectivo, Tarjeta, Transferencia, etc.

        public ICollection<Pago> Pagos { get; set; } = new List<Pago>();
    }
}
