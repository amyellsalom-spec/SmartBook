using System.ComponentModel.DataAnnotations;

namespace SmartBook.Application.DTOs
{
    public class LibroDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Nivel { get; set; } = string.Empty;
        public int Stock { get; set; }
        public string Tipo { get; set; } = string.Empty;
        public string Editorial { get; set; } = string.Empty;
        public string Edicion { get; set; } = string.Empty;
        public DateTime FechaCreacion { get; set; }
    }

    public class CreateLibroDto
    {
        [Required, MaxLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [Required, MaxLength(50)]
        public string Nivel { get; set; } = string.Empty;

        [Required, MaxLength(50)]
        public string Tipo { get; set; } = string.Empty;

        [MaxLength(100)]
        public string Editorial { get; set; } = string.Empty;

        [MaxLength(50)]
        public string Edicion { get; set; } = string.Empty;
    }

    public class UpdateLibroDto
    {
        [Required, MaxLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [Required, MaxLength(50)]
        public string Nivel { get; set; } = string.Empty;

        [Required, MaxLength(50)]
        public string Tipo { get; set; } = string.Empty;

        [MaxLength(100)]
        public string Editorial { get; set; } = string.Empty;

        [MaxLength(50)]
        public string Edicion { get; set; } = string.Empty;
    }
}