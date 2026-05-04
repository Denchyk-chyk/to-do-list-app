using Microsoft.AspNetCore.Identity;
using UsersData;

namespace WebApp.Infrastructure;

/// <summary>
/// Provides methods for seeding initial identity data into the database.
/// </summary>
public static class IdentityDataSeeder
{
    /// <summary>
    /// Asynchronously seeds the application with default users.
    /// </summary>
    /// <param name="userManager">The manager used to handle user creation and persistence.</param>
    /// <returns>A task representing the asynchronous seeding operation.</returns>
    public static async Task SeedUsersAsync(UserManager<UserIdentityEntity> userManager)
    {
        var usersToSeed = new List<(string Id, string Name, string Email)>
        {
            ("user-denys", "Denys", "denys@todo.com"),
            ("user-manager", "Manager", "manager@todo.com"),
            ("user-tester", "Tester", "tester@todo.com")
        };

        foreach (var (id, name, email) in usersToSeed)
        {
            var existingUser = await userManager.FindByIdAsync(id);

            if (existingUser == null)
            {
                var user = new UserIdentityEntity
                {
                    Id = id,
                    UserName = name,
                    Email = email,
                    RegistrationDate = DateTime.UtcNow,
                    SecurityStamp = Guid.NewGuid().ToString(),
                    ConcurrencyStamp = Guid.NewGuid().ToString()
                };

                var password = id.Replace("-", "_").ToLower();
                var result = await userManager.CreateAsync(user, password);

                if (result.Succeeded)
                {
                    Console.WriteLine($"[SEED] User {name} created successfully.");
                }
                else
                {
                    var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                    Console.WriteLine($"[SEED ERROR] Failed to seed user {name}: {errors}");
                }
            }
        }
    }
}
