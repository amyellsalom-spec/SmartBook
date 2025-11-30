using SmartBook.Application.DTOs;
using SmartBook.Application.Interfaces;
using SmartBook.Domain.Entities;
using SmartBook.Domain.Exceptions;
using SmartBook.Domain.Interfaces;
using Microsoft.Extensions.Configuration;

namespace SmartBook.Application.Services
{
    public class UsuarioService : IUsuarioService
    {
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly IConfiguration _configuration;

        public UsuarioService(IUsuarioRepository usuarioRepository, IConfiguration configuration)
        {
            _usuarioRepository = usuarioRepository;
            _configuration = configuration;
        }

        public async Task<AuthResponseDto> LoginAsync(LoginDto loginDto)
        {
            var usuario = await _usuarioRepository.GetByEmailAsync(loginDto.Email);

            if (usuario == null || !VerifyPassword(loginDto.Password, usuario.PasswordHash))
                throw new BusinesException("Credenciales inválidas");

            if (!usuario.EmailConfirmado)
                throw new BusinesException("Debe confirmar su email antes de iniciar sesión");

            if (!usuario.Activo)
                throw new BusinesException("Usuario inactivo");

            // Token temporal (sin JWT por ahora)
            var token = "temp_token_" + Guid.NewGuid().ToString();

            return new AuthResponseDto
            {
                Token = token,
                Expira = DateTime.UtcNow.AddHours(1),
                Usuario = usuario.Nombres,
                Rol = usuario.Rol
            };
        }

        public async Task<bool> RegisterAsync(RegisterDto registerDto)
        {
            if (!registerDto.Email.ToLower().EndsWith("@cecar.edu.co"))
                throw new BusinesException("Solo se permiten correos institucionales de CECAR");

            if (await _usuarioRepository.ExistsByEmailAsync(registerDto.Email))
                throw new BusinesException("Ya existe un usuario con este email");

            if (await _usuarioRepository.ExistsByIdentificacionAsync(registerDto.Identificacion))
                throw new BusinesException("Ya existe un usuario con esta identificación");

            var usuario = new Usuario
            {
                Identificacion = registerDto.Identificacion,
                Nombres = RemoveAccents(registerDto.Nombres),
                Email = registerDto.Email,
                PasswordHash = HashPassword(registerDto.Password),
                Rol = registerDto.Rol,
                TokenVerificacion = Guid.NewGuid().ToString(),
                TokenExpiracion = DateTime.UtcNow.AddHours(1)
            };

            await _usuarioRepository.AddAsync(usuario);
            await _usuarioRepository.SaveAsync();

            return true;
        }

        public async Task<bool> ConfirmarEmailAsync(string token)
        {
            var usuarios = await _usuarioRepository.FindAsync(u => u.TokenVerificacion == token);
            var usuario = usuarios.FirstOrDefault();

            if (usuario == null || usuario.TokenExpiracion < DateTime.UtcNow)
                throw new BusinesException("Token inválido o expirado");

            usuario.EmailConfirmado = true;
            usuario.TokenVerificacion = null;
            usuario.TokenExpiracion = null;

            _usuarioRepository.Update(usuario);
            await _usuarioRepository.SaveAsync();

            return true;
        }

        private string HashPassword(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password);
        }

        private bool VerifyPassword(string password, string passwordHash)
        {
            return BCrypt.Net.BCrypt.Verify(password, passwordHash);
        }

        private string RemoveAccents(string text)
        {
            var normalizedString = text.Normalize(System.Text.NormalizationForm.FormD);
            var stringBuilder = new System.Text.StringBuilder();

            foreach (var c in normalizedString)
            {
                var unicodeCategory = System.Globalization.CharUnicodeInfo.GetUnicodeCategory(c);
                if (unicodeCategory != System.Globalization.UnicodeCategory.NonSpacingMark)
                    stringBuilder.Append(c);
            }

            return stringBuilder.ToString().Normalize(System.Text.NormalizationForm.FormC);
        }
    }
}