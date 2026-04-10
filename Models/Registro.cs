using ParkID.Models;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ParkID.Models
{
    public class Registro
    {
        [Key]
        public int IdRegistro { get; set; }

        [Required]
        public int IdVehiculo { get; set; }
        [ForeignKey("IdVehiculo")]
        public virtual Vehiculo? Vehiculo { get; set; } // <--- Para traer la Placa

        [Required]
        public int IdPuesto { get; set; }
        [ForeignKey("IdPuesto")]
        public virtual Puesto? Puesto { get; set; } // <--- Para traer el Código del Puesto (A-01, etc)

        public DateTime FechaEntrada { get; set; } = DateTime.Now;

        public DateTime? FechaSalida { get; set; }

        public decimal? ValorPagado { get; set; } // Opcional: Para guardar cuánto pagó al salir
    }
}