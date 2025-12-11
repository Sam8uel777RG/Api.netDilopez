namespace ApiFinalApi.Models
{
    public class ServicioReserva
    {
        public int ServicioId { get; set; }
        public Servicio Servicio { get; set; } = null!;

        public int ReservaId { get; set; }
        public Reserva Reserva { get; set; } = null!;

    }
}
