using DPWA_P1.Models;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace DPWA_P1.Models
{
    public class Rol
    {
        [Key]
        public int RolId { get; set; }

        [Required, StringLength(50)]
        public string Nombre { get; set; }  // "Administrador" | "Cliente"

        public ICollection<Usuario> Usuarios { get; set; } = new List<Usuario>();
    }


}