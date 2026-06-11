using GestionHotel.Entidades.Habitaciones;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace GestionHotel.Datos.DataContext
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions options) : base(options)
        {
        }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.Entity<Piso>(entity =>
            {
                entity.HasIndex(p => p.Numero)
                .IsUnique();
                entity.ToTable(t => t.HasCheckConstraint("CK_Piso_Numero_MayorQueCero", "Numero > 0"));
            });

            builder.Entity<TipoHabitacion>(entity =>
            {
                entity.HasIndex(th => th.Nombre).IsUnique();
                entity.Property(th => th.Nombre).IsRequired().HasMaxLength(50);
                entity.Property(th => th.Descripcion).IsRequired().HasMaxLength(150);
                entity.Property(th => th.Precio).HasPrecision(18, 2);
            });

            builder.Entity<EstadoHabitacion>(entity =>
            {
                entity.HasIndex(eh => eh.Nombre).IsUnique();
                entity.Property(eh=> eh.Nombre).IsRequired().HasMaxLength(30);
            });

        }
        public DbSet<Piso> Pisos { get; set; }
        public DbSet<TipoHabitacion> TiposHabitaciones { get; set; }
        public DbSet<EstadoHabitacion> EstadosHabitaciones { get; set; }
        
    }
}
