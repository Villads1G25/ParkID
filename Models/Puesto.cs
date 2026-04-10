using System.ComponentModel.DataAnnotations;

namespace ParkID.Models
{
    public class Puesto
    {
        [Key]
        public int IdPuesto { get; set; }

        [Required]
        [Display(Name = "Código")]
        public string CodigoPuesto { get; set; }

        [Required]
        public string Zona { get; set; }

        [Required]
        [Display(Name = "Tipo de Vehículo")]
        public string TipoVehiculo { get; set; }

        [Required]
        [Display(Name = "Estado")]
        public string EstadoPuesto { get; set; } = "Disponible";
    }
}