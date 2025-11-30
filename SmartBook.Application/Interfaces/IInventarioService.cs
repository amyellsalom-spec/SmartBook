using SmartBook.Application.DTOs;

namespace SmartBook.Application.Interfaces
{
    public interface IInventarioService
    {
        Task<IEnumerable<InventarioDto>> GetInventarioCompletoAsync();
        Task<InventarioDto?> GetInventarioPorLibroAsync(int libroId);
        Task<IEnumerable<InventarioDto>> GetInventarioPorLoteAsync(string lote);
        Task<StockDto?> GetStockAsync(int libroId);
        Task<IEnumerable<StockDto>> GetAllStocksAsync();
    }
}