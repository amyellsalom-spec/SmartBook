using Microsoft.AspNetCore.Mvc;
using SmartBook.Application.DTOs;
using SmartBook.Application.Interfaces;

namespace SmartBookAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    // [Authorize]  // Temporalmente comentado
    public class IngresosController : ControllerBase
    {
        private readonly IIngresoService _ingresoService;

        public IngresosController(IIngresoService ingresoService)
        {
            _ingresoService = ingresoService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var ingresos = await _ingresoService.GetAllAsync();
                return Ok(ingresos);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var ingreso = await _ingresoService.GetByIdAsync(id);
                if (ingreso == null)
                    return NotFound(new { message = "Ingreso no encontrado" });

                return Ok(ingreso);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("lote/{lote}")]
        public async Task<IActionResult> GetByLote(string lote)
        {
            try
            {
                var ingreso = await _ingresoService.GetByLoteAsync(lote);
                if (ingreso == null)
                    return NotFound(new { message = "Ingreso no encontrado" });

                return Ok(ingreso);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("fecha")]
        public async Task<IActionResult> GetByFechaRange(
            [FromQuery] DateTime desde,
            [FromQuery] DateTime hasta)
        {
            try
            {
                var ingresos = await _ingresoService.GetByFechaRangeAsync(desde, hasta);
                return Ok(ingresos);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("libro/{libroId:int}")]
        public async Task<IActionResult> GetByLibro(int libroId)
        {
            try
            {
                var ingresos = await _ingresoService.GetByLibroAsync(libroId);
                return Ok(ingresos);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateIngresoDto ingresoDto)
        {
            try
            {
                var ingreso = await _ingresoService.CreateAsync(ingresoDto);
                return CreatedAtAction(nameof(GetById), new { id = ingreso.Id }, ingreso);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}