using SmartBook.Application.DTOs;
using SmartBook.Domain.Entities;

namespace SmartBook.Application.Interfaces
{
    public interface IClienteService
    {
        Task<Cliente> CreateAsync(CreateClienteDto clienteDto);
        Task<Cliente> GetByIdAsync(int id);
        Task<Cliente> GetByIdentificacionAsync(string identificacion);
        Task<IEnumerable<Cliente>> SearchAsync(string nombres = null);
        Task<Cliente> UpdateAsync(int id, UpdateClienteDto clienteDto);
        Task<bool> DeleteAsync(int id);
    }
}