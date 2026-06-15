using GestionHotel.Compartidos.Constants;
using GestionHotel.Datos.Users;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace GestionHotel.Datos.DataContext
{
    public static class Seeding
    {
        private static readonly string[] RolesIniciales = { Roles.Administrador, Roles.Recepcionista };
        public static async Task SeedRolesYUsuarioAdminAsync(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var configuration = serviceProvider.GetRequiredService<IConfiguration>();

            foreach (var rol in RolesIniciales)
            {
                if (!await roleManager.RoleExistsAsync(rol))
                {
                    var resultado = await roleManager.CreateAsync(new IdentityRole(rol));
                    if (!resultado.Succeeded)
                    {
                        throw new InvalidOperationException("No se pudo crear el rol");
                    }
                }
            }

            var emailAdmin = configuration["AdminSeed:Email"] ?? throw new InvalidOperationException("No se configuró AdminSeed:Email"); ;
            var passwordAdmin = configuration["AdminSeed:Password"] ?? throw new InvalidOperationException( "No se configuró AdminSeed:Password");

            var usuarioAdmin = await userManager.FindByEmailAsync(emailAdmin);
            if (usuarioAdmin is null)
            {
                usuarioAdmin = new ApplicationUser
                {
                    UserName = emailAdmin,
                    Email = emailAdmin,
                    Activo = true,
                    FechaCreacion = DateTime.UtcNow,
                    DebeCambiarPassword = true,
                };

                var resultado = await userManager.CreateAsync(usuarioAdmin, passwordAdmin);
                if (!resultado.Succeeded)
                {
                    throw new InvalidOperationException("No se pudo crear el usuario");

                }
            }
            if (!await userManager.IsInRoleAsync(usuarioAdmin, Roles.Administrador))
            {
                var resultadoRol = await userManager.AddToRoleAsync(usuarioAdmin, Roles.Administrador);
                if (!resultadoRol.Succeeded)
                {
                    throw new InvalidOperationException("No se pudo asignar el rol al usuario");
                }
            }
        }
    }
}
