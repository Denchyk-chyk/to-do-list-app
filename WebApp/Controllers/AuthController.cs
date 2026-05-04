using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using UsersData;
using WebApp.Infrastructure;
using WebApp.Models.Input;

namespace WebApp.Controllers;

/// <summary>
/// Provides authentication and user account management actions including registration, login, and logout.
/// </summary>
/// <param name="userManager">The manager for handling user-related operations and persistence.</param>
/// <param name="signInManager">The manager for handling user sign-in and sign-out logic.</param>
public class AuthController(UserManager<UserIdentityEntity> userManager, SignInManager<UserIdentityEntity> signInManager) : Controller
{
    /// <summary>
    /// Displays the registration view to the user.
    /// </summary>
    /// <returns>The view containing the registration form.</returns>
    [HttpGet]
    public IActionResult Register() => this.View();

    /// <summary>
    /// Processes a user registration request.
    /// </summary>
    /// <param name="model">The view model containing user registration data.</param>
    /// <returns>A redirect to the login page on success, or the registration view with errors on failure.</returns>
    [HttpPost]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!this.ModelState.IsValid)
        {
            return this.View(model);
        }

        var user = new UserIdentityEntity
        {
            UserName = model.UserName,
            Email = model.Email,
            RegistrationDate = DateTime.UtcNow,
            SecurityStamp = Guid.NewGuid().ToString(),
            ConcurrencyStamp = Guid.NewGuid().ToString()
        };

        var result = await userManager.CreateAsync(user, model.Password);

        if (result.Succeeded)
        {
            await signInManager.SignInAsync(user, isPersistent: false);
            return this.RedirectToAction(ControllersNavigator.CommonActions.AllAction, ControllersNavigator.TodoLists.Controller);
        }

        foreach (var error in result.Errors)
        {
            this.ModelState.AddModelError("", error.Description);
        }

        return this.View(model);
    }

    /// <summary>
    /// Displays the login view to the user.
    /// </summary>
    /// <returns>The view containing the login form.</returns>
    [HttpGet]
    public IActionResult Login() => this.View();

    /// <summary>
    /// Processes a user login request using the provided credentials.
    /// </summary>
    /// <param name="model">The view model containing the user identifier and password.</param>
    /// <returns>A redirect to the task list on success, or the login view with errors on failure.</returns>
    [HttpPost]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!this.ModelState.IsValid)
        {
            return this.View(model);
        }

        var result = await signInManager.PasswordSignInAsync(model.UserName, model.Password, model.RememberMe, false);

        if (result.Succeeded)
        {
            return this.RedirectToAction(ControllersNavigator.CommonActions.AllAction, ControllersNavigator.TodoLists.Controller);
        }

        this.ModelState.AddModelError("", "Incorrect login or password.");
        return this.View(model);
    }

    /// <summary>
    /// Logs the current user out of the application and clears the authentication session.
    /// </summary>
    /// <returns>A redirect to the login page.</returns>
    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        await signInManager.SignOutAsync();
        return this.RedirectToAction(ControllersNavigator.CommonActions.AllAction, ControllersNavigator.TodoLists.Controller);
    }
}
