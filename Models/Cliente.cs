using ParkID.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ParkID.Models
{
    public class Cliente
    {
        // Clave primaria
        [Key]
        public int IdCliente { get; set; }

        // Tipo de documento (CC, CE, etc.)
        [Required]
        [StringLength(20)]
        public string TipoDocumento { get; set; } = string.Empty;

        // Número de documento único
        [Required]
        [StringLength(20)]
        public string Documento { get; set; } = string.Empty;

        // Nombre completo del cliente
        [Required]
        [StringLength(100)]
        public string NombreCompleto { get; set; } = string.Empty;

        // Correo electrónico (opcional)
        [EmailAddress]
        [StringLength(100)]
        public string? Correo { get; set; }

        // Teléfono (opcional)
        public long? Telefono { get; set; }

        // Clave foránea hacia Empresa (opcional)
        public int? IdEmpresa { get; set; }

        [ForeignKey(nameof(IdEmpresa))]
        public Empresa? Empresa { get; set; }
    }
}