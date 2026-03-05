using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace DPWA_P1.Models
{
    public class Destinatario
    {
        [Key]
        public int DestinatarioId { get; set; }

        [Required]
        public int ClienteId { get; set; }
        public Cliente Cliente { get; set; }

        [Required, StringLength(200)]
        public string Nombre { get; set; }

        [Required, StringLength(30)]
        public string Telefono { get; set; }

        [Required, StringLength(250)]
        public string Direccion { get; set; }

        [Required, StringLength(80)]
        public string Ciudad { get; set; }

        [Required, StringLength(80)]
        public string Pais { get; set; }

        // Navegación
        public ICollection<Envio> Envios { get; set; } = new List<Envio>();
    }
}
