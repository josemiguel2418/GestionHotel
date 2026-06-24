using GestionHotel.Datos.Users;
using GestionHotel.Entidades.Clientes;
using GestionHotel.Entidades.Habitaciones;
using GestionHotel.Entidades.Reservas;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace GestionHotel.Datos.DataContext
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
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
                entity.Property(eh => eh.Nombre).IsRequired().HasMaxLength(30);
            });

            builder.Entity<Habitacion>(entity =>
            {
                entity.HasIndex(h => h.NumeroHabitacion).IsUnique();

                entity.ToTable(t => t.HasCheckConstraint("CK_Habitaciones_NumeroHabitacion_MayorQueCero", "NumeroHabitacion > 0"));

                entity.HasOne(h => h.Piso)
                  .WithMany()
                  .HasForeignKey(h => h.PisoId)
                  .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(h => h.TipoHabitacion)
                      .WithMany()
                      .HasForeignKey(h => h.TipoHabitacionId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(h => h.EstadoHabitacion)
                      .WithMany()
                      .HasForeignKey(h => h.EstadoHabitacionId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<Cliente>(entity =>
            {
                entity.Property(c => c.Nombre).IsRequired().HasMaxLength(60);
                entity.Property(c => c.Apellido).IsRequired().HasMaxLength(60);
                entity.Property(c => c.Identificacion).IsRequired().HasColumnType("char(11)");
                entity.ToTable(c => c.HasCheckConstraint("CK_Clientes_Identificacion_Longitud", "LEN(Identificacion) = 11"));
                entity.HasIndex(c => c.Identificacion).IsUnique();

                entity.HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(c => c.UsuarioCreacionId)
                .OnDelete(DeleteBehavior.Restrict);
                entity.HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(c => c.UsuarioModificacionId)
                .OnDelete(DeleteBehavior.Restrict);
                entity.HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(c => c.UsuarioDesactivacionId)
                .OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<EstadoReserva>(entity =>
            {
                entity.Property(er => er.Id).ValueGeneratedNever();
                entity.HasIndex(er => er.Nombre).IsUnique();
                entity.Property(er => er.Nombre).IsRequired().HasMaxLength(30);

            });

            builder.Entity<Reserva>(entity =>
            {
                entity.Property(r => r.Precio).HasPrecision(18, 2);
                entity.Property(r => r.FechaEntrada).IsRequired();
                entity.Property(r => r.FechaSalida).IsRequired();
                entity.Property(r => r.UsuarioCreacionId).IsRequired();

                entity.HasOne(r => r.Cliente)
                .WithMany()
                .HasForeignKey(r => r.ClienteId)
                .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(r => r.Habitacion)
                    .WithMany()
                    .HasForeignKey(r => r.HabitacionId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne<EstadoReserva>()
                    .WithMany()
                    .HasForeignKey(r => r.EstadoReservaId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(c => c.UsuarioCreacionId)
                .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(c => c.UsuarioModificacionId)
                .OnDelete(DeleteBehavior.Restrict);

            });
        }
        public DbSet<Piso> Pisos { get; set; }
        public DbSet<TipoHabitacion> TiposHabitaciones { get; set; }
        public DbSet<EstadoHabitacion> EstadosHabitaciones { get; set; }
        public DbSet<Habitacion> Habitaciones { get; set; }
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<EstadoReserva> EstadosReservas { get; set; }
        public DbSet<Reserva> Reservas { get; set; }

    }
}
