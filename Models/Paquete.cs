using System.ComponentModel.DataAnnotations;
namespace DPWA_P1.Models
{
    public class Paquete
    {
        [Key]
        public int PaqueteId { get; set; }

        [Required]
        public int EnvioId { get; set; }
        public Envio Envio { get; set; }

        [Required]
        public decimal Peso { get; set; }

        public decimal? Alto { get; set; }
        public decimal? Ancho { get; set; }
        public decimal? Largo { get; set; }

        [StringLength(200)]
        public string DescripcionContenido { get; set; }

        public decimal? ValorDeclarado { get; set; }
    }
}
