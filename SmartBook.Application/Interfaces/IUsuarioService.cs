using SmartBook.Application.DTOs;

namespace SmartBook.Application.Interfaces
{
    public interface IUsuarioService
    {
        Task<AuthResponseDto> LoginAsync(LoginDto loginDto);
        Task<bool> RegisterAsync(RegisterDto registerDto);
        Task<bool> ConfirmarEmailAsync(string token);
    }
}