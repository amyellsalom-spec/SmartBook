using System.ComponentModel.DataAnnotations;

namespace SmartBook.Domain.Entities
{
    public class Libro
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [Required, MaxLength(50)]
        public string Nivel { get; set; } = string.Empty;

        public int Stock { get; set; } = 0;

        [Required, MaxLength(50)]
        public string Tipo { get; set; } = string.Empty;

        [MaxLength(100)]
        public string Editorial { get; set; } = string.Empty;

        [MaxLength(50)]
        public string Edicion { get; set; } = string.Empty;

        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
        public DateTime? FechaActualizacion { get; set; }
    }
}