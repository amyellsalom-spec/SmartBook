using SmartBook.Domain.Entities;

namespace SmartBook.Domain.Interfaces
{
    public interface IIngresoRepository : IRepository<Ingreso>
    {
        Task<Ingreso?> GetByLoteAsync(string lote);
        Task<IEnumerable<Ingreso>> GetByFechaRangeAsync(DateTime desde, DateTime hasta);
        Task<IEnumerable<Ingreso>> GetByLibroAsync(int libroId);
        Task<string> GenerateNextLoteAsync();
    }
}