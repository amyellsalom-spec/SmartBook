using System.ComponentModel.DataAnnotations;

namespace SmartBook.Application.DTOs
{
    public class CreateClienteDto
    {
        [Required, MaxLength(20)]
        public string Identificacion { get; set; } = string.Empty;

        [Required, MaxLength(200)]
        public string Nombres { get; set; } = string.Empty;

        [Required, EmailAddress, MaxLength(100)]
        public string Email { get; set; } = string.Empty;

        [Required, MaxLength(15)]
        public string Celular { get; set; } = string.Empty;

        [Required]
        public DateTime FechaNacimiento { get; set; }
    }

    public class UpdateClienteDto
    {
        [Required, MaxLength(20)]
        public string Identificacion { get; set; } = string.Empty;

        [Required, MaxLength(200)]
        public string Nombres { get; set; } = string.Empty;

        [Required, EmailAddress, MaxLength(100)]
        public string Email { get; set; } = string.Empty;

        [Required, MaxLength(15)]
        public string Celular { get; set; } = string.Empty;

        [Required]
        public DateTime FechaNacimiento { get; set; }
    }
}