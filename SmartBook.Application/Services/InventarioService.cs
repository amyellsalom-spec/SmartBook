using SmartBook.Application.DTOs;
using SmartBook.Application.Interfaces;
using SmartBook.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace SmartBook.Application.Services
{
    public class InventarioService : IInventarioService
    {
        private readonly ILibroRepository _libroRepository;
        private readonly IIngresoRepository _ingresoRepository;

        public InventarioService(ILibroRepository libroRepository, IIngresoRepository ingresoRepository)
        {
            _libroRepository = libroRepository;
            _ingresoRepository = ingresoRepository;
        }

        public async Task<IEnumerable<InventarioDto>> GetInventarioCompletoAsync()
        {
            var libros = await _libroRepository.GetAllAsync();
            var ingresos = await _ingresoRepository.GetAllAsync();

            var inventario = libros.Select(libro =>
            {
                var ingresosLibro = ingresos.Where(i => i.LibroId == libro.Id).ToList();
                var totalIngresado = ingresosLibro.Sum(i => i.Unidades);
                var valorVentaPromedio = ingresosLibro.Any() ? ingresosLibro.Average(i => i.ValorVentaPublico) : 0;

                return new InventarioDto
                {
                    LibroId = libro.Id,
                    LibroNombre = libro.Nombre,
                    Nivel = libro.Nivel,
                    Tipo = libro.Tipo,
                    StockActual = libro.Stock,
                    TotalIngresado = totalIngresado,
                    TotalVendido = totalIngresado - libro.Stock, // Asumiendo que las ventas reducen el stock
                    ValorVentaPromedio = valorVentaPromedio
                };
            });

            return inventario;
        }

        public async Task<InventarioDto?> GetInventarioPorLibroAsync(int libroId)
        {
            var libro = await _libroRepository.GetByIdAsync(libroId);
            if (libro == null) return null;

            var ingresos = await _ingresoRepository.GetByLibroAsync(libroId);
            var ingresosList = ingresos.ToList();

            var totalIngresado = ingresosList.Sum(i => i.Unidades);
            var valorVentaPromedio = ingresosList.Any() ? ingresosList.Average(i => i.ValorVentaPublico) : 0;

            return new InventarioDto
            {
                LibroId = libro.Id,
                LibroNombre = libro.Nombre,
                Nivel = libro.Nivel,
                Tipo = libro.Tipo,
                StockActual = libro.Stock,
                TotalIngresado = totalIngresado,
                TotalVendido = totalIngresado - libro.Stock,
                ValorVentaPromedio = valorVentaPromedio
            };
        }

        public async Task<IEnumerable<InventarioDto>> GetInventarioPorLoteAsync(string lote)
        {
            var ingresos = await _ingresoRepository.FindAsync(i => i.Lote == lote);
            var resultado = new List<InventarioDto>();

            foreach (var ingreso in ingresos)
            {
                var libro = await _libroRepository.GetByIdAsync(ingreso.LibroId);
                if (libro != null)
                {
                    resultado.Add(new InventarioDto
                    {
                        LibroId = libro.Id,
                        LibroNombre = libro.Nombre,
                        Nivel = libro.Nivel,
                        Tipo = libro.Tipo,
                        StockActual = libro.Stock,
                        TotalIngresado = ingreso.Unidades,
                        ValorVentaPromedio = ingreso.ValorVentaPublico
                    });
                }
            }

            return resultado;
        }

        public async Task<StockDto?> GetStockAsync(int libroId)
        {
            var libro = await _libroRepository.GetByIdAsync(libroId);
            if (libro == null) return null;

            return new StockDto
            {
                LibroId = libro.Id,
                LibroNombre = libro.Nombre,
                StockDisponible = libro.Stock
            };
        }

        public async Task<IEnumerable<StockDto>> GetAllStocksAsync()
        {
            var libros = await _libroRepository.GetAllAsync();
            return libros.Select(libro => new StockDto
            {
                LibroId = libro.Id,
                LibroNombre = libro.Nombre,
                StockDisponible = libro.Stock
            });
        }
    }
}