using System.ComponentModel.DataAnnotations;

namespace ParkID.Models
{
    public class Empresa
    {
        // clave primaria
        [Key]
        public int IdEmpresa { get; set; }

        // nombre de la empresa
        [Required]
        public string NombreEmpresa { get; set; }

        // nit de la empresa (entero)
        public int? NIT { get; set; }

        // AGREGA ESTA LÍNEA AQUÍ:
        public string? UsuarioLogueado { get; set; }
    }
}