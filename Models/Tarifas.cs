
using System.ComponentModel.DataAnnotations;

namespace ParkID.Models
{
    public class Tarifa
    {
        // clave primaria
        [Key]
        public int IdTarifa { get; set; }

        // tipo de vehiculo
        [Required]
        public string TipoVehiculo { get; set; }

        // tipo de membresia
        [Required]
        public string TipoMembresia { get; set; }

        // valor de la tarifa
        [Required]
        public int Valor { get; set; }
    }
}
