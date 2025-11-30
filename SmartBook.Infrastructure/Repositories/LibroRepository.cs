using Microsoft.EntityFrameworkCore;
using SmartBook.Domain.Entities;
using SmartBook.Domain.Interfaces;
using SmartBook.Infrastructure.Data;

namespace SmartBook.Infrastructure.Repositories
{
    public class LibroRepository : BaseRepository<Libro>, ILibroRepository
    {
        public LibroRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<Libro?> GetByUniqueKeyAsync(string nombre, string nivel, string tipo, string edicion)
        {
            return await _context.Libros
                .FirstOrDefaultAsync(l =>
                    l.Nombre == nombre &&
                    l.Nivel == nivel &&
                    l.Tipo == tipo &&
                    l.Edicion == edicion);
        }

        public async Task<bool> ExistsByUniqueKeyAsync(string nombre, string nivel, string tipo, string edicion)
        {
            return await _context.Libros
                .AnyAsync(l =>
                    l.Nombre == nombre &&
                    l.Nivel == nivel &&
                    l.Tipo == tipo &&
                    l.Edicion == edicion);
        }

        public async Task<IEnumerable<Libro>> SearchAsync(string? nombre = null, string? nivel = null, string? tipo = null, string? editorial = null)
        {
            var query = _context.Libros.AsQueryable();

            if (!string.IsNullOrEmpty(nombre))
                query = query.Where(l => l.Nombre.Contains(nombre));

            if (!string.IsNullOrEmpty(nivel))
                query = query.Where(l => l.Nivel.Contains(nivel));

            if (!string.IsNullOrEmpty(tipo))
                query = query.Where(l => l.Tipo.Contains(tipo));

            if (!string.IsNullOrEmpty(editorial))
                query = query.Where(l => l.Editorial != null && l.Editorial.Contains(editorial));

            return await query.ToListAsync();
        }
    }
}