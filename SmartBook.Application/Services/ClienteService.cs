using SmartBook.Application.DTOs;
using SmartBook.Application.Interfaces;
using SmartBook.Domain.Entities;
using SmartBook.Domain.Exceptions;
using SmartBook.Domain.Interfaces;

namespace SmartBook.Application.Services
{
    public class ClienteService : IClienteService
    {
        private readonly IClienteRepository _clienteRepository;

        public ClienteService(IClienteRepository clienteRepository)
        {
            _clienteRepository = clienteRepository;
        }

        public async Task<Cliente> CreateAsync(CreateClienteDto clienteDto)
        {
            // Validar edad (mínimo 14 años)
            var edad = DateTime.Today.Year - clienteDto.FechaNacimiento.Year;
            if (DateTime.Today < clienteDto.FechaNacimiento.AddYears(edad)) edad--;

            if (edad < 14)
                throw new BusinesException("El cliente debe tener al menos 14 años");

            // Validar unicidad
            if (await _clienteRepository.ExistsByIdentificacionAsync(clienteDto.Identificacion))
                throw new BusinesException("Ya existe un cliente con esta identificación");

            if (await _clienteRepository.ExistsByEmailAsync(clienteDto.Email))
                throw new BusinesException("Ya existe un cliente con este email");

            if (await _clienteRepository.ExistsByCelularAsync(clienteDto.Celular))
                throw new BusinesException("Ya existe un cliente con este celular");

            var cliente = new Cliente
            {
                Identificacion = clienteDto.Identificacion,
                Nombres = RemoveAccents(clienteDto.Nombres),
                Email = clienteDto.Email,
                Celular = clienteDto.Celular,
                FechaNacimiento = clienteDto.FechaNacimiento
            };

            await _clienteRepository.AddAsync(cliente);
            await _clienteRepository.SaveAsync();

            return cliente;
        }

        public async Task<Cliente?> GetByIdAsync(int id)
        {
            return await _clienteRepository.GetByIdAsync(id);
        }

        public async Task<Cliente?> GetByIdentificacionAsync(string identificacion)
        {
            return await _clienteRepository.GetByIdentificacionAsync(identificacion);
        }

        public async Task<IEnumerable<Cliente>> SearchAsync(string nombres = null)
        {
            if (string.IsNullOrEmpty(nombres))
                return await _clienteRepository.GetAllAsync();

            return await _clienteRepository.FindAsync(c => c.Nombres.Contains(nombres));
        }

        public async Task<Cliente?> UpdateAsync(int id, UpdateClienteDto clienteDto)
        {
            var cliente = await _clienteRepository.GetByIdAsync(id);
            if (cliente == null) return null;

            // Validaciones de unicidad
            var clienteExistente = await _clienteRepository.GetByIdentificacionAsync(clienteDto.Identificacion);
            if (clienteExistente != null && clienteExistente.Id != id)
                throw new BusinesException("Ya existe otro cliente con esta identificación");

            cliente.Identificacion = clienteDto.Identificacion;
            cliente.Nombres = RemoveAccents(clienteDto.Nombres);
            cliente.Email = clienteDto.Email;
            cliente.Celular = clienteDto.Celular;
            cliente.FechaNacimiento = clienteDto.FechaNacimiento;
            cliente.FechaActualizacion = DateTime.UtcNow;

            _clienteRepository.Update(cliente);
            await _clienteRepository.SaveAsync();

            return cliente;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var cliente = await _clienteRepository.GetByIdAsync(id);
            if (cliente == null) return false;

            _clienteRepository.Remove(cliente);
            return await _clienteRepository.SaveAsync();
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