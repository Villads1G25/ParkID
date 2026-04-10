using ParkID.Models;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema; // Requerido para ForeignKey

namespace ParkID.Models
{
    public class Membresia
    {
        [Key]
        public int IdMembresia { get; set; }

        public int IdCliente { get; set; }

        public int IdTarifa { get; set; }

        public DateTime FechaInicio { get; set; }

        public DateTime FechaFin { get; set; }

        public string Estado { get; set; }

        public string? UsuarioLogueado { get; set; }

        // Aquí está el truco:
        // Vinculamos la propiedad 'Tarifa' con la columna 'IdTarifa'
        [ForeignKey("IdTarifa")]
        public virtual Tarifa? Tarifa { get; set; }
    }
}