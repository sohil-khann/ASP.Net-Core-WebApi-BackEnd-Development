using Microsoft.EntityFrameworkCore;
using TASKManager.Helpers;
using TASKManager.Models;

namespace TASKManager.Data
{
    public static class DataSeeder
    {
        public static void SeedAdminUser(IServiceProvider serviceProvider)
        {
            using (var scope = serviceProvider.CreateScope())
            {
                var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

                dbContext.Database.EnsureCreated();

                var adminExists = dbContext.Users.Any(x => x.Role == "Admin");

                if (!adminExists)
                {
                    var adminUser = new User
                    {
                        Username = "admin",
                        PasswordHash = PasswordHelper.HashPassword("Admin@123"),
                        Role = "Admin"
                    };

                    dbContext.Users.Add(adminUser);
                    dbContext.SaveChanges();
                }
            }
        }
    }
}
