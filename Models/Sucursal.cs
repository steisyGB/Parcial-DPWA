using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace DPWA_P1.Models
{
 
    public class Sucursal
    {
        [Key]
        public int SucursalId { get; set; }

        [Required, StringLength(120)]
        public string Nombre { get; set; }

        [Required, StringLength(250)]
        public string Direccion { get; set; }

        [Required, StringLength(30)]
        public string Telefono { get; set; }

        [Required]
        public int DepartamentoId { get; set; }
        public Departamento Departamento { get; set; }

        // Navegación
        public ICollection<Envio> EnviosOrigen { get; set; } = new List<Envio>();
        public ICollection<Envio> EnviosDestino { get; set; } = new List<Envio>();
        public ICollection<Pago> PagosRegistrados { get; set; } = new List<Pago>();
    }
}
