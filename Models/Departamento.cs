using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace DPWA_P1.Models
{
 
    public class Departamento
    {
        [Key]
        public int DepartamentoId { get; set; }

        [Required, StringLength(80)]
        public string Nombre { get; set; }

        public ICollection<Sucursal> Sucursales { get; set; } = new List<Sucursal>();
    }
}
