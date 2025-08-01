using Microsoft.EntityFrameworkCore;
using PasaYaAPI.Models;

namespace PasaYaAPI.Models
{
    public class PasaYaDbContext : DbContext
    {
        public PasaYaDbContext(DbContextOptions<PasaYaDbContext> options) : base(options)
        {
        }

        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Articulo> Articulos { get; set; }
        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Presentacion> Presentaciones { get; set; }
        public DbSet<Carrito> Carritos { get; set; }
        public DbSet<CarritoDetalle> CarritoDetalles { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Carrito>()
                .HasKey(c => c.CarritoID);

            modelBuilder.Entity<CarritoDetalle>()
                .HasKey(cd => cd.CarritoDetalleID);

            modelBuilder.Entity<Carrito>()
                .HasMany(c => c.CarritoDetalles)
                .WithOne(cd => cd.Carrito)
                .HasForeignKey(cd => cd.CarritoID)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<CarritoDetalle>()
                .HasOne(cd => cd.Articulo)
                .WithMany()
                .HasForeignKey(cd => cd.ArticuloID);

        }

    }
}
