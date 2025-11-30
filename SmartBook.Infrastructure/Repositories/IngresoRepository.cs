using Microsoft.EntityFrameworkCore;
using SmartBook.Domain.Entities;
using SmartBook.Domain.Interfaces;
using SmartBook.Infrastructure.Data;

namespace SmartBook.Infrastructure.Repositories
{
    public class IngresoRepository : BaseRepository<Ingreso>, IIngresoRepository
    {
        public IngresoRepository(AppDbContext context) : base(context) { }

        public async Task<Ingreso?> GetByLoteAsync(string lote)
        {
            return await _context.Ingresos
                .Include(i => i.Libro)
                .FirstOrDefaultAsync(i => i.Lote == lote);
        }

        public async Task<IEnumerable<Ingreso>> GetByFechaRangeAsync(DateTime desde, DateTime hasta)
        {
            return await _context.Ingresos
                .Include(i => i.Libro)
                .Where(i => i.Fecha >= desde && i.Fecha <= hasta)
                .ToListAsync();
        }

        public async Task<IEnumerable<Ingreso>> GetByLibroAsync(int libroId)
        {
            return await _context.Ingresos
                .Where(i => i.LibroId == libroId)
                .ToListAsync();
        }

        public async Task<string> GenerateNextLoteAsync()
        {
            var year = DateTime.Now.Year;
            var lastLote = await _context.Ingresos
                .Where(i => i.Lote.StartsWith(year.ToString()))
                .OrderByDescending(i => i.Lote)
                .FirstOrDefaultAsync();

            return lastLote == null ? $"{year}-1" : $"{year}-{int.Parse(lastLote.Lote.Split('-')[1]) + 1}";
        }
    }
}