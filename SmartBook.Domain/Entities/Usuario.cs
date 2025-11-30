using System.ComponentModel.DataAnnotations;

namespace SmartBook.Domain.Entities
{
    public class Usuario
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(20)]
        public string Identificacion { get; set; } = string.Empty;

        [Required, MaxLength(200)]
        public string Nombres { get; set; } = string.Empty;

        [Required, EmailAddress, MaxLength(100)]
        public string Email { get; set; } = string.Empty;

        [Required, MaxLength(255)]
        public string PasswordHash { get; set; } = string.Empty;

        [Required, MaxLength(20)]
        public string Rol { get; set; } = "Vendedor";

        public bool EmailConfirmado { get; set; } = false;
        public string? TokenVerificacion { get; set; }
        public DateTime? TokenExpiracion { get; set; }
        public bool Activo { get; set; } = true;
        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
        public DateTime? FechaActualizacion { get; set; }
    }
}