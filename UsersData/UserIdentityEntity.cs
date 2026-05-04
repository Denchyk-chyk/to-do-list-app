using Microsoft.AspNetCore.Identity;

namespace UsersData;

/// <summary>
/// Represents the identity user entity with additional profile information.
/// </summary>
public class UserIdentityEntity : IdentityUser
{
    /// <summary>
    /// Gets or sets the date and time when the user account was created.
    /// </summary>
    public DateTime RegistrationDate { get; set; } = DateTime.UtcNow;
}
