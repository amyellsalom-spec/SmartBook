using System.ComponentModel.DataAnnotations;

namespace SmartBook.Domain.Entities
{
    public class Venta
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(50)]
        public string NumeroReciboPago { get; set; } = string.Empty;

        public DateTime Fecha { get; set; } = DateTime.UtcNow;

        [Required]
        public int ClienteId { get; set; }
        public Cliente Cliente { get; set; } = null!;

        [Required]
        public int UsuarioId { get; set; }
        public Usuario Usuario { get; set; } = null!;

        public string? Observaciones { get; set; }

        public ICollection<DetalleVenta> Detalles { get; set; } = new List<DetalleVenta>();
    }
}