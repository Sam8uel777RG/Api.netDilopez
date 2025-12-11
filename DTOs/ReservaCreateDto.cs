using System.ComponentModel.DataAnnotations;

namespace ApiFinalApi.DTOs
{
    public class ReservaCreateDto
    {
        [Required]
        public int ClienteId { get; set; }
        public DateTime FechaReserva { get; set; } = DateTime.UtcNow;
        public string? Observaciones { get; set; }
        [Required, MinLength(1)]
        public List<int> ServicioIds { get; set; } = new();

    }
}
