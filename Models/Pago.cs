using System; // <--- Importante para DateTime
using System.ComponentModel.DataAnnotations;

namespace ParkID.Models
{
    public class Pago
    {
        // clave primaria
        [Key]
        public int IdPago { get; set; }

        // id de la membresia pagada
        public int IdMembresia { get; set; }

        // fecha del pago
        public DateTime FechaPago { get; set; } = DateTime.Now;

        // monto del pago
        public int Monto { get; set; }

        // metodo de pago
        [Required]
        public string MetodoPago { get; set; }
    }
}
