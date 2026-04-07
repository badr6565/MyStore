using Microsoft.AspNetCore.Identity;
using MyApp4.Data;
using MyApp4.Models;

namespace MyApp4.Services
{
    public class SeedService
    {
        public static async Task SeedDatabase(IServiceProvider serviceProvider) {


            using var scope = serviceProvider.CreateScope();
            MyApp4Context? context = scope.ServiceProvider.GetRequiredService<MyApp4Context>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            UserManager<Users>? userManager = scope.ServiceProvider.GetRequiredService<UserManager<Users>>();
            ILogger<SeedService>? logger = scope.ServiceProvider.GetRequiredService<ILogger<SeedService>>();

            try
            {
                logger.LogInformation("ensur that database is created");
                await context.Database.EnsureCreatedAsync();

                logger.LogInformation("Seeding roles.");
                await AddRoleAsync(roleManager, "Admin");
                await AddRoleAsync(roleManager, "User");

                logger.LogInformation("Seeding admin user.");
                var adminEmail = "Admin@store.com";
                if (await userManager.FindByEmailAsync(adminEmail) == null)
                {

                    var adminUser = new Users
                    {

                        FullName = "badr",
                        UserName = adminEmail,
                        NormalizedUserName = adminEmail.ToUpper(),
                        Email = adminEmail,
                        NormalizedEmail = adminEmail.ToUpper(),
                        EmailConfirmed = true,
                        SecurityStamp = Guid.NewGuid().ToString()


                    };
                    var result = await userManager.CreateAsync(adminUser, "Admin@123");
                    if (result.Succeeded)
                    {
                        logger.LogInformation("assigning admin role to the admin user ");
                        await userManager.AddToRoleAsync(adminUser, "Admin");

                    }
                    else
                    {
                        logger.LogError("Failed to craete admin user : {Error}", String.Join(",", result.Errors.Select(e => e.Description)));



                    }




                }
            }
            catch (Exception ex) { logger.LogError(ex, "an error occurred while sending the database "); }
        }
        private static async Task AddRoleAsync(RoleManager<IdentityRole> roleManager, String roleName) {
            if (!await roleManager.RoleExistsAsync(roleName)) {
                var result = await roleManager.CreateAsync(new IdentityRole(roleName));
                if (!result.Succeeded)
                {
                    throw new Exception($"failed to craete role '{roleName}':{String.Join(",", result.Errors.Select(e => e.Description))}");
                
                }
            } 
        }
    }
}
