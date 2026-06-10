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

        }
        public DbSet<Piso> Pisos { get; set; }
        
    }
}
