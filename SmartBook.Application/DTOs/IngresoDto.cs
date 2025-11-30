using System.ComponentModel.DataAnnotations;

namespace SmartBook.Application.DTOs
{
    public class IngresoDto
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public int LibroId { get; set; }
        public string LibroNombre { get; set; } = string.Empty;
        public string Lote { get; set; } = string.Empty;
        public int Unidades { get; set; }
        public decimal ValorCompra { get; set; }
        public decimal ValorVentaPublico { get; set; }
    }

    public class CreateIngresoDto
    {
        [Required]
        public int LibroId { get; set; }

        [Required, Range(1, int.MaxValue)]
        public int Unidades { get; set; }

        [Required, Range(0.01, double.MaxValue)]
        public decimal ValorCompra { get; set; }

        [Required, Range(0.01, double.MaxValue)]
        public decimal ValorVentaPublico { get; set; }
    }
}