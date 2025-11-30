using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace SmartBookAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    // [Authorize]//
    public class VentasController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetVentas()
        {
            return Ok(new { message = "Endpoint para obtener ventas" });
        }

        [HttpPost]
        public IActionResult CrearVenta()
        {
            return Ok(new { message = "Endpoint para crear venta" });
        }

        [HttpGet("{id}")]
        public IActionResult GetVenta(int id)
        {
            return Ok(new { message = $"Endpoint para obtener venta {id}" });
        }

        [HttpGet("cliente/{clienteId}")]
        public IActionResult GetVentasPorCliente(int clienteId)
        {
            return Ok(new { message = $"Endpoint para ventas del cliente {clienteId}" });
        }
    }
}