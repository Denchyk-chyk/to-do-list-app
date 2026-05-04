using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace UsersData;

/// <summary>
/// The database context for managing user authentication and profile data.
/// </summary>
public class UsersDbContext(DbContextOptions<UsersDbContext> options) : IdentityDbContext<UserIdentityEntity>(options)
{
}
