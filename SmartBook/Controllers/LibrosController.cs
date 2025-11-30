using Microsoft.AspNetCore.Mvc;
using SmartBook.Application.DTOs;
using SmartBook.Application.Interfaces;

namespace SmartBookAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    // [Authorize]  // Temporalmente comentado
    public class LibrosController : ControllerBase
    {
        private readonly ILibroService _libroService;

        public LibrosController(ILibroService libroService)
        {
            _libroService = libroService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var libros = await _libroService.GetAllAsync();
                return Ok(libros);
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
                var libro = await _libroService.GetByIdAsync(id);
                if (libro == null)
                    return NotFound(new { message = "Libro no encontrado" });

                return Ok(libro);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("buscar")]
        public async Task<IActionResult> Search(
            [FromQuery] string? nombre = null,
            [FromQuery] string? nivel = null,
            [FromQuery] string? tipo = null,
            [FromQuery] string? editorial = null)
        {
            try
            {
                var libros = await _libroService.SearchAsync(nombre, nivel, tipo, editorial);
                return Ok(libros);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateLibroDto libroDto)
        {
            try
            {
                var libro = await _libroService.CreateAsync(libroDto);
                return CreatedAtAction(nameof(GetById), new { id = libro.Id }, libro);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateLibroDto libroDto)
        {
            try
            {
                var libro = await _libroService.UpdateAsync(id, libroDto);
                if (libro == null)
                    return NotFound(new { message = "Libro no encontrado" });

                return Ok(libro);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var result = await _libroService.DeleteAsync(id);
                if (!result)
                    return NotFound(new { message = "Libro no encontrado" });

                return Ok(new { message = "Libro eliminado correctamente" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}