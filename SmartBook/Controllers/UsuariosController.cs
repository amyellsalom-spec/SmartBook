using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartBook.Application.DTOs;
using SmartBook.Application.Interfaces;

namespace SmartBookAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    //[Authorize(Roles = "Admin")]//
    public class UsuariosController : ControllerBase
    {
        private readonly IUsuarioService _usuarioService;

        public UsuariosController(IUsuarioService usuarioService)
        {
            _usuarioService = usuarioService;
        }

        [HttpGet]
        public async Task<IActionResult> GetUsuarios()
        {
            // Implementar lógica para obtener usuarios
            return Ok(new { message = "Endpoint para obtener usuarios" });
        }

        [HttpPost("crear")]
        public async Task<IActionResult> CrearUsuario([FromBody] RegisterDto registerDto)
        {
            try
            {
                var result = await _usuarioService.RegisterAsync(registerDto);
                return Ok(new { message = "Usuario creado exitosamente" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}