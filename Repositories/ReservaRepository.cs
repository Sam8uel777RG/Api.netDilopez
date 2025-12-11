using ApiFinalApi.Data;
using ApiFinalApi.DTOs;
using ApiFinalApi.Interfaces;
using ApiFinalApi.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiFinalApi.Repositories
{
    public class ReservaRepository : GenericRepository<Reserva>, IReservaRepository
    {
        public ReservaRepository(AppDbContext context) : base(context) { }

        public async Task<Reserva?> CreateAsync(ReservaCreateDto dto)
        {
            // Cargar los servicios desde la base de datos
            var servicios = await _context.Servicios
                .Where(s => dto.ServicioIds.Contains(s.ServicioId))
                .ToListAsync();

            if (servicios.Count != dto.ServicioIds.Count)
            {
                // Algunos servicios no existen
                return null;
            }

            var nueva = new Reserva
            {
                ClienteId = dto.ClienteId,
                FechaReserva = dto.FechaReserva,
                Observaciones = dto.Observaciones,
                Estado = "Pendiente"
            };

            // Agregar los servicios a la colección de navegación
            // Entity Framework manejará automáticamente la inserción en ServicioReserva
            foreach (var servicio in servicios)
            {
                nueva.ServiciosReservas.Add(new ServicioReserva
                {
                    ServicioId = servicio.ServicioId,
                    Servicio = servicio,
                    Reserva = nueva
                });
            }

            _context.Reservas.Add(nueva);
            await _context.SaveChangesAsync(); // EF inserta automáticamente en ServicioReserva

            return await _context.Reservas
                .Include(r => r.Cliente)
                .Include(r => r.ServiciosReservas)
                .ThenInclude(sr => sr.Servicio)
                .FirstOrDefaultAsync(r => r.ReservaId == nueva.ReservaId);
        }

        public async Task<Reserva?> UpdateAsync(int id, ReservaUpdateDto dto)
        {
            var reserva = await _context.Reservas.FindAsync(id);
            if (reserva == null) return null;

            reserva.Estado = dto.Estado;
            reserva.Observaciones = dto.Observaciones;

            await _context.SaveChangesAsync();

            // Incluir Cliente y la colección de servicios asociados
            return await _context.Reservas
                .Include(r => r.Cliente)
                .Include(r => r.ServiciosReservas)
                    .ThenInclude(sr => sr.Servicio)
                .FirstOrDefaultAsync(r => r.ReservaId == id);
        }

        public async Task<IEnumerable<Reserva>> GetReservasByClienteAsync(int clienteId)
        {
            return await _context.Reservas
                .Where(r => r.ClienteId == clienteId)
                .Include(r => r.ServiciosReservas)
                    .ThenInclude(sr => sr.Servicio)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Reserva?> GetReservaCompletaAsync(int id)
        {
            return await _context.Reservas
                .Include(r => r.Cliente)
                .Include(r => r.ServiciosReservas)
                    .ThenInclude(sr => sr.Servicio)
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.ReservaId == id);
        }

        public async Task<IEnumerable<Reserva>> GetReservasCompletasAsync()
        {
            return await _context.Reservas
                .Include(r => r.Cliente)
                .Include(r => r.ServiciosReservas)
                    .ThenInclude(sr => sr.Servicio)
                .ToListAsync();
        }
    }
}
