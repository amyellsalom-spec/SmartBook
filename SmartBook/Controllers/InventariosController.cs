using Microsoft.AspNetCore.Mvc;
using SmartBook.Application.Interfaces;

namespace SmartBookAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    // [Authorize]  // Temporalmente comentado
    public class InventariosController : ControllerBase
    {
        private readonly IInventarioService _inventarioService;

        public InventariosController(IInventarioService inventarioService)
        {
            _inventarioService = inventarioService;
        }

        [HttpGet]
        public async Task<IActionResult> GetInventarioCompleto()
        {
            try
            {
                var inventario = await _inventarioService.GetInventarioCompletoAsync();
                return Ok(inventario);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("libro/{libroId:int}")]
        public async Task<IActionResult> GetInventarioPorLibro(int libroId)
        {
            try
            {
                var inventario = await _inventarioService.GetInventarioPorLibroAsync(libroId);
                if (inventario == null)
                    return NotFound(new { message = "Libro no encontrado" });

                return Ok(inventario);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("lote/{lote}")]
        public async Task<IActionResult> GetInventarioPorLote(string lote)
        {
            try
            {
                var inventario = await _inventarioService.GetInventarioPorLoteAsync(lote);
                return Ok(inventario);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("stock/{libroId:int}")]
        public async Task<IActionResult> GetStock(int libroId)
        {
            try
            {
                var stock = await _inventarioService.GetStockAsync(libroId);
                if (stock == null)
                    return NotFound(new { message = "Libro no encontrado" });

                return Ok(stock);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("stock")]
        public async Task<IActionResult> GetAllStocks()
        {
            try
            {
                var stocks = await _inventarioService.GetAllStocksAsync();
                return Ok(stocks);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}