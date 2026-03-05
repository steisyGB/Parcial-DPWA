using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace DPWA_P1.Models
{
    public class EstadoEnvio
    {
        [Key]
        public int EstadoId { get; set; }

        [Required, StringLength(80)]
        public string NombreEstado { get; set; }

        [StringLength(250)]
        public string Descripcion { get; set; }

        public ICollection<Envio> Envios { get; set; } = new List<Envio>();
        public ICollection<HistorialEstadoEnvio> Historiales { get; set; } = new List<HistorialEstadoEnvio>();
    }
}
