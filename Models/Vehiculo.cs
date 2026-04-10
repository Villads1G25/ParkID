using System.ComponentModel.DataAnnotations;

namespace ParkID.Models
{
    public class Vehiculo
    {
        // clave primaria
        [Key]
        public int IdVehiculo { get; set; }

        // placa unica del vehiculo
        [Required]
        public string Placa { get; set; }

        // tipo de vehiculo
        [Required]
        public string TipoVehiculo { get; set; }

        // relacion con cliente
        public int IdCliente { get; set; }

        // AGREGA ESTA LÍNEA EXACTAMENTE ASÍ:
        public string? UsuarioLogueado { get; set; }
    }
}