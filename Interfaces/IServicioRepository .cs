using ApiFinalApi.DTOs;
using ApiFinalApi.Models;

namespace ApiFinalApi.Interfaces
{
    public interface IServicioRepository : IGenericRepository<Servicio>
    {
        Task<Servicio> CreateAsync(ServicioCreateDto dto);
        Task<Servicio?> UpdateAsync(int id, ServicioUpdateDto dto);
        Task<Servicio?> GetServicioWithReservasAsync(int id);
    }
}
