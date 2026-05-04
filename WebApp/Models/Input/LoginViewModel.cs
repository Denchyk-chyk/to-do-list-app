using System.ComponentModel.DataAnnotations;

namespace WebApp.Models.Input;

/// <summary>
/// Data transfer object for the user login process.
/// </summary>
public class LoginViewModel
{
    /// <summary>
    /// Gets or sets the username to authenticate.
    /// </summary>
    [Required(ErrorMessage = "User name is required.")]
    [Display(Name = "User name")]
    public string UserName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the password for authentication.
    /// </summary>
    [Required(ErrorMessage = "Password is required.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets a value indicating whether to persist the login session across browser restarts.
    /// </summary>
    [Display(Name = "Remember me?")]
    public bool RememberMe { get; set; }
}
