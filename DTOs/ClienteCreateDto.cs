using System.ComponentModel.DataAnnotations;

namespace ApiFinalApi.DTOs
{
    public class ClienteCreateDto
    {
        [Required, StringLength(100)]
        public string Nombre { get; set; } = null!;
        [Required, EmailAddress]
        public string Email { get; set; } = null!;
        [Phone]
        public string? Telefono { get; set; }
    }
}
