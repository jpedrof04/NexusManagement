using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using nexwebapp.Models;

namespace nexwebapp.Data
{
    public class AppDbSeed
    {
        public static async Task SeedAsync(IServiceProvider services)
        {
            var userManager = services.GetRequiredService<UserManager<Usuario>>();
            //gerencia usuarios, hash de senha, validação etc
            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
            //gerencia roles/papeis

            // =========================
            // 🔹 ROLES
            // =========================
            string[] roles = { "admin", "normaluser" };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                    await roleManager.CreateAsync(new IdentityRole(role));
            //idempotencia
            }


            // =========================
            // 🔹 USERS
            // =========================
            await CreateUser(userManager, "admin", "admin@teste.com", "Admin", "admin");
            await CreateUser(userManager, "user1", "user1@teste.com", "Normal", "normaluser");
            await CreateUser(userManager, "user2", "user2@teste.com", "Normal", "normaluser");
        }

        private static async Task CreateUser(
            UserManager<Usuario> userManager,
            string username,
            string email,
            string nivel,
            string role)
        {
            var existingUser = await userManager.FindByEmailAsync(email);
            //₢riação de usuarios
            if (existingUser != null)
                return;

            var user = new Usuario
            {
                UserName = username,
                Email = email,
                EmailConfirmed = true,
                Cargo = nivel,
                Status = "Ativo",
                Nivel = nivel
            };

            var result = await userManager.CreateAsync(user, "senha");
            //o hash de senha vem aqui

            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(user, role);
                //associação com role
            }
        }
    }
}