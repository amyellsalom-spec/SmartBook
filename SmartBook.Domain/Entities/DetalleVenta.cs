using System.ComponentModel.DataAnnotations;

namespace SmartBook.Domain.Entities
{
    public class DetalleVenta
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int VentaId { get; set; }
        public Venta Venta { get; set; } = null!;

        [Required]
        public int LibroId { get; set; }
        public Libro Libro { get; set; } = null!;

        [Required, Range(1, int.MaxValue)]
        public int Unidades { get; set; }

        [Required, Range(0.01, double.MaxValue)]
        public decimal PrecioUnitario { get; set; }
    }
}