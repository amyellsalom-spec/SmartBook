using Microsoft.EntityFrameworkCore;
using SmartBook.Domain.Entities;

namespace SmartBook.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Libro> Libros { get; set; }
        public DbSet<Ingreso> Ingresos { get; set; }
        public DbSet<Venta> Ventas { get; set; }
        public DbSet<DetalleVenta> DetalleVentas { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Usuarios
            modelBuilder.Entity<Usuario>()
                .HasIndex(u => u.Identificacion)
                .IsUnique();

            modelBuilder.Entity<Usuario>()
                .HasIndex(u => u.Email)
                .IsUnique();

            // Clientes
            modelBuilder.Entity<Cliente>()
                .HasIndex(c => c.Identificacion)
                .IsUnique();

            modelBuilder.Entity<Cliente>()
                .HasIndex(c => c.Email)
                .IsUnique();

            modelBuilder.Entity<Cliente>()
                .HasIndex(c => c.Celular)
                .IsUnique();

            // Libros
            modelBuilder.Entity<Libro>()
                .HasIndex(l => new { l.Nombre, l.Nivel, l.Tipo, l.Edicion })
                .IsUnique();

            // Ventas
            modelBuilder.Entity<Venta>()
                .HasMany(v => v.Detalles)
                .WithOne(d => d.Venta)
                .HasForeignKey(d => d.VentaId)
                .OnDelete(DeleteBehavior.Cascade);

            // Ingresos
            modelBuilder.Entity<Ingreso>()
                .HasOne(i => i.Libro)
                .WithMany()
                .HasForeignKey(i => i.LibroId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}