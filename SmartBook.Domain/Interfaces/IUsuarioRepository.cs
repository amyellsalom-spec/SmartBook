using SmartBook.Domain.Entities;

namespace SmartBook.Domain.Interfaces
{
    public interface IUsuarioRepository : IRepository<Usuario>
    {
        Task<Usuario?> GetByEmailAsync(string email);
        Task<Usuario?> GetByIdentificacionAsync(string identificacion);
        Task<bool> ExistsByEmailAsync(string email);
        Task<bool> ExistsByIdentificacionAsync(string identificacion);
    }
}