using System.ComponentModel.DataAnnotations;
namespace ApiFinalApi.DTOs
{
    public class ServicioUpdateDto
    {
        [Required]
        public string Nombre { get; set; } = null!;

        public string? Descripcion { get; set; }

        [Range(0, double.MaxValue)]
        public decimal Precio { get; set; }
    }
}
