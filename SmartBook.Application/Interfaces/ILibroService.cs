using SmartBook.Application.DTOs;
using SmartBook.Domain.Entities;

namespace SmartBook.Application.Interfaces
{
    public interface ILibroService
    {
        Task<Libro> CreateAsync(CreateLibroDto libroDto);
        Task<Libro?> GetByIdAsync(int id);
        Task<IEnumerable<Libro>> GetAllAsync();
        Task<IEnumerable<Libro>> SearchAsync(string? nombre = null, string? nivel = null, string? tipo = null, string? editorial = null);
        Task<Libro?> UpdateAsync(int id, UpdateLibroDto libroDto);
        Task<bool> DeleteAsync(int id);
    }
}