using SmartBook.Application.DTOs;
using SmartBook.Application.Interfaces;
using SmartBook.Domain.Entities;
using SmartBook.Domain.Exceptions;
using SmartBook.Domain.Interfaces;

namespace SmartBook.Application.Services
{
    public class IngresoService : IIngresoService
    {
        private readonly IIngresoRepository _ingresoRepository;
        private readonly ILibroRepository _libroRepository;

        public IngresoService(IIngresoRepository ingresoRepository, ILibroRepository libroRepository)
        {
            _ingresoRepository = ingresoRepository;
            _libroRepository = libroRepository;
        }

        public async Task<Ingreso> CreateAsync(CreateIngresoDto ingresoDto)
        {
            // Verificar que el libro existe
            var libro = await _libroRepository.GetByIdAsync(ingresoDto.LibroId);
            if (libro == null)
            {
                throw new BusinesException("El libro especificado no existe");
            }

            // Generar número de lote automático
            var lote = await _ingresoRepository.GenerateNextLoteAsync();

            var ingreso = new Ingreso
            {
                Fecha = DateTime.UtcNow,
                LibroId = ingresoDto.LibroId,
                Lote = lote,
                Unidades = ingresoDto.Unidades,
                ValorCompra = ingresoDto.ValorCompra,
                ValorVentaPublico = ingresoDto.ValorVentaPublico
            };

            // Actualizar stock del libro
            libro.Stock += ingresoDto.Unidades;
            libro.FechaActualizacion = DateTime.UtcNow;

            await _ingresoRepository.AddAsync(ingreso);
            _libroRepository.Update(libro);
            await _ingresoRepository.SaveAsync();

            return ingreso;
        }

        public async Task<Ingreso?> GetByIdAsync(int id)
        {
            return await _ingresoRepository.GetByIdAsync(id);
        }

        public async Task<Ingreso?> GetByLoteAsync(string lote)
        {
            return await _ingresoRepository.GetByLoteAsync(lote);
        }

        public async Task<IEnumerable<Ingreso>> GetByFechaRangeAsync(DateTime desde, DateTime hasta)
        {
            return await _ingresoRepository.GetByFechaRangeAsync(desde, hasta.AddDays(1)); // Incluir el día completo
        }

        public async Task<IEnumerable<Ingreso>> GetByLibroAsync(int libroId)
        {
            return await _ingresoRepository.GetByLibroAsync(libroId);
        }

        public async Task<IEnumerable<Ingreso>> GetAllAsync()
        {
            return await _ingresoRepository.GetAllAsync();
        }
    }
}