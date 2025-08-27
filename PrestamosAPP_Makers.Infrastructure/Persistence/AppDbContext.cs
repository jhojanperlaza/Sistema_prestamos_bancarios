using Microsoft.EntityFrameworkCore;
using PrestamosAPP_Makers.Domain.Entidades;


namespace PrestamosAPP_Makers.Infrastructure.Persistence
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> opt) : base(opt) { }

        public DbSet<Usuario> Usuarios => Set<Usuario>();
        public DbSet<Prestamo> Prestamos => Set<Prestamo>();

        protected override void OnModelCreating(ModelBuilder b)
        {
            b.Entity<Usuario>(e =>
            {
                e.HasKey(x => x.Id);
                e.HasIndex(x => x.Correo).IsUnique();
                e.Property(x => x.Correo).IsRequired().HasMaxLength(150);
                e.Property(x => x.Rol).IsRequired().HasMaxLength(20);
            });

            b.Entity<Prestamo>(e =>
            {
                e.HasKey(x => x.Id);
                e.Property(x => x.Monto).HasColumnType("decimal(18,2)");
                e.HasOne(x => x.Usuario)
                 .WithMany()
                 .HasForeignKey(x => x.UsuarioId)
                 .OnDelete(DeleteBehavior.Restrict);
                e.HasIndex(x => x.Estado);
            });
        }
    }
}
