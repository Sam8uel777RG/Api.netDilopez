namespace ApiFinalApi.DTOs
{
    public class ClienteUpdateDto
    {
        public string Nombre { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string? Telefono { get; set; }
    }
}
