using SmartBook.Domain.Entities;

namespace SmartBook.Domain.Interfaces
{
    public interface IClienteRepository : IRepository<Cliente>
    {
        Task<Cliente?> GetByIdentificacionAsync(string identificacion);
        Task<bool> ExistsByIdentificacionAsync(string identificacion);
        Task<bool> ExistsByEmailAsync(string email);
        Task<bool> ExistsByCelularAsync(string celular);
    }
}