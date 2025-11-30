using SmartBook.Application.DTOs;
using SmartBook.Application.Interfaces;
using SmartBook.Domain.Entities;
using SmartBook.Domain.Exceptions;
using SmartBook.Domain.Interfaces;

namespace SmartBook.Application.Services
{
    public class LibroService : ILibroService
    {
        private readonly ILibroRepository _libroRepository;

        public LibroService(ILibroRepository libroRepository)
        {
            _libroRepository = libroRepository;
        }

        public async Task<Libro> CreateAsync(CreateLibroDto libroDto)
        {
            // Validar que no exista un libro con los mismos datos únicos
            if (await _libroRepository.ExistsByUniqueKeyAsync(libroDto.Nombre, libroDto.Nivel, libroDto.Tipo, libroDto.Edicion))
            {
                throw new BusinesException("Ya existe un libro con el mismo nombre, nivel, tipo y edición");
            }

            var libro = new Libro
            {
                Nombre = libroDto.Nombre.ToUpper(),
                Nivel = libroDto.Nivel.ToUpper(),
                Tipo = libroDto.Tipo,
                Editorial = libroDto.Editorial,
                Edicion = libroDto.Edicion,
                Stock = 0
            };

            await _libroRepository.AddAsync(libro);
            await _libroRepository.SaveAsync();

            return libro;
        }

        public async Task<Libro?> GetByIdAsync(int id)
        {
            return await _libroRepository.GetByIdAsync(id);
        }

        public async Task<IEnumerable<Libro>> GetAllAsync()
        {
            return await _libroRepository.GetAllAsync();
        }

        public async Task<IEnumerable<Libro>> SearchAsync(string? nombre = null, string? nivel = null, string? tipo = null, string? editorial = null)
        {
            var libros = await _libroRepository.GetAllAsync();

            if (!string.IsNullOrEmpty(nombre))
                libros = libros.Where(l => l.Nombre.Contains(nombre, StringComparison.OrdinalIgnoreCase));

            if (!string.IsNullOrEmpty(nivel))
                libros = libros.Where(l => l.Nivel.Contains(nivel, StringComparison.OrdinalIgnoreCase));

            if (!string.IsNullOrEmpty(tipo))
                libros = libros.Where(l => l.Tipo.Contains(tipo, StringComparison.OrdinalIgnoreCase));

            if (!string.IsNullOrEmpty(editorial))
                libros = libros.Where(l => l.Editorial != null && l.Editorial.Contains(editorial, StringComparison.OrdinalIgnoreCase));

            return libros;
        }

        public async Task<Libro?> UpdateAsync(int id, UpdateLibroDto libroDto)
        {
            var libro = await _libroRepository.GetByIdAsync(id);
            if (libro == null) return null;

            // Validar que no exista otro libro con los mismos datos únicos
            var libroExistente = await _libroRepository.GetByUniqueKeyAsync(libroDto.Nombre, libroDto.Nivel, libroDto.Tipo, libroDto.Edicion);
            if (libroExistente != null && libroExistente.Id != id)
            {
                throw new BusinesException("Ya existe otro libro con el mismo nombre, nivel, tipo y edición");
            }

            libro.Nombre = libroDto.Nombre.ToUpper();
            libro.Nivel = libroDto.Nivel.ToUpper();
            libro.Tipo = libroDto.Tipo;
            libro.Editorial = libroDto.Editorial;
            libro.Edicion = libroDto.Edicion;
            libro.FechaActualizacion = DateTime.UtcNow;

            _libroRepository.Update(libro);
            await _libroRepository.SaveAsync();

            return libro;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var libro = await _libroRepository.GetByIdAsync(id);
            if (libro == null) return false;

            _libroRepository.Remove(libro);
            return await _libroRepository.SaveAsync();
        }
    }
}