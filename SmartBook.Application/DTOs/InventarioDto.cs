namespace SmartBook.Application.DTOs
{
    public class InventarioDto
    {
        public int LibroId { get; set; }
        public string LibroNombre { get; set; } = string.Empty;
        public string Nivel { get; set; } = string.Empty;
        public string Tipo { get; set; } = string.Empty;
        public int StockActual { get; set; }
        public int TotalIngresado { get; set; }
        public int TotalVendido { get; set; }
        public decimal ValorVentaPromedio { get; set; }
    }

    public class StockDto
    {
        public int LibroId { get; set; }
        public string LibroNombre { get; set; } = string.Empty;
        public int StockDisponible { get; set; }
    }
}