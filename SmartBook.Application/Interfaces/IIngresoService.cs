using SmartBook.Application.DTOs;
using SmartBook.Domain.Entities;

namespace SmartBook.Application.Interfaces
{
    public interface IIngresoService
    {
        Task<Ingreso> CreateAsync(CreateIngresoDto ingresoDto);
        Task<Ingreso?> GetByIdAsync(int id);
        Task<Ingreso?> GetByLoteAsync(string lote);
        Task<IEnumerable<Ingreso>> GetByFechaRangeAsync(DateTime desde, DateTime hasta);
        Task<IEnumerable<Ingreso>> GetByLibroAsync(int libroId);
        Task<IEnumerable<Ingreso>> GetAllAsync();
    }
}