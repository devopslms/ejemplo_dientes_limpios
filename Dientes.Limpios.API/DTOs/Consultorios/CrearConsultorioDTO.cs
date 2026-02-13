using System.ComponentModel.DataAnnotations;

namespace Dientes.Limpios.API.DTOs.Consultorios
{
    public class CrearConsultorioDTO
    {
        [Required]
        [StringLength(150)]
        public required string Nombre { get; set; }
    }
}
