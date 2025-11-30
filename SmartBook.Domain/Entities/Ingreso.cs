using System.ComponentModel.DataAnnotations;

namespace SmartBook.Domain.Entities
{
    public class Ingreso
    {
        [Key]
        public int Id { get; set; }

        public DateTime Fecha { get; set; } = DateTime.UtcNow;

        [Required]
        public int LibroId { get; set; }
        public Libro Libro { get; set; } = null!;

        [Required, MaxLength(20)]
        public string Lote { get; set; } = string.Empty;

        [Required, Range(1, int.MaxValue)]
        public int Unidades { get; set; }

        [Required, Range(0.01, double.MaxValue)]
        public decimal ValorCompra { get; set; }

        [Required, Range(0.01, double.MaxValue)]
        public decimal ValorVentaPublico { get; set; }
    }
}