using Microsoft.EntityFrameworkCore;
using SmartBook.Domain.Entities;
using SmartBook.Domain.Interfaces;
using SmartBook.Infrastructure.Data;

namespace SmartBook.Infrastructure.Repositories
{
    public class ClienteRepository : BaseRepository<Cliente>, IClienteRepository
    {
        public ClienteRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<Cliente?> GetByIdentificacionAsync(string identificacion)
        {
            return await _context.Clientes
                .FirstOrDefaultAsync(c => c.Identificacion == identificacion);
        }

        public async Task<bool> ExistsByIdentificacionAsync(string identificacion)
        {
            return await _context.Clientes
                .AnyAsync(c => c.Identificacion == identificacion);
        }

        public async Task<bool> ExistsByEmailAsync(string email)
        {
            return await _context.Clientes
                .AnyAsync(c => c.Email == email);
        }

        public async Task<bool> ExistsByCelularAsync(string celular)
        {
            return await _context.Clientes
                .AnyAsync(c => c.Celular == celular);
        }
    }
}