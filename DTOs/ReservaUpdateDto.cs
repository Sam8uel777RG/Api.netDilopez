using System.ComponentModel.DataAnnotations;
namespace ApiFinalApi.DTOs
{
    public class ReservaUpdateDto
    {
        [Required]
        public string Estado { get; set; } = null!; // Pendiente/Confirmada/Cancelada

        public string? Observaciones { get; set; }
    }
}
