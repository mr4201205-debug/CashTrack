using CashTrack.Api.Contracts.Auth;
using CashTrack.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;

namespace CashTrack.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase //built in microsoft class for web api controllers (https, 400 responses etc.)
{
    private readonly UserManager<ApplicationUser> _users;
    private readonly SignInManager<ApplicationUser> _signIn;
    private readonly IPasswordHasher<ApplicationUser> _hasher;

    // ASP.NET Core injects these through the constructor, like Spring's @Autowired.
    public AuthController(
        UserManager<ApplicationUser> users,
        SignInManager<ApplicationUser> signIn,
        IPasswordHasher<ApplicationUser> hasher)
    {
        _users = users;
        _signIn = signIn;
        _hasher = hasher;
    }

    // [AllowAnonymous] opts out of the "login required" default for this endpoint so new users can register.
    [AllowAnonymous]
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest request)
    {
        var user = new ApplicationUser
        {
            Id = Guid.CreateVersion7(),
            UserName = request.Email,
            Email = request.Email
        };

        // CreateAsync validates the password against our rules (in IdentityServiceExtension.cs), hashes it with a random
        // salt, and saves the user. The plain password is never stored or logged.
        var result = await _users.CreateAsync(user, request.Password);

        if (!result.Succeeded)
        {
            // Turn Identity's errors (too short, email taken) into a standard 400 response.
            foreach (var error in result.Errors)
                ModelState.AddModelError(error.Code, error.Description);

            return ValidationProblem(ModelState);
        }

        return StatusCode(StatusCodes.Status201Created, new RegisterResponse(user.Id, user.Email!));
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        var user = await _users.FindByEmailAsync(request.Email);

        if (user is null)
        {
            // Do the same amount of work as a real check, so response time does not
            // reveal whether this email has an account.
            _hasher.HashPassword(new ApplicationUser(), request.Password);
            return InvalidCredentials();
        }

        // lockoutOnFailure: true counts this failure and locks the account at 5.
        var result = await _signIn.CheckPasswordSignInAsync(user, request.Password, lockoutOnFailure: true);

        if (result.IsLockedOut)
        {
            // We tell the user, because a silent failure for a correct password is confusing.
            // Tradeoff: this reveals the account exists after repeated failures.
            return Problem(
                statusCode: StatusCodes.Status429TooManyRequests,
                title: "Too many failed attempts. Try again in a few minutes.");
        }

        if (!result.Succeeded)
            return InvalidCredentials();

        //Issue the session cookie. isPersistent: false makes it a session
        // cookie that the browser discards when it closes (the idle timeout still applies).
        await _signIn.SignInAsync(user, isPersistent: true);

        return Ok(new LoginResponse(user.Id, user.Email!));
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        await _signIn.SignOutAsync();   // tells the browser to delete the cookie
        return NoContent();
    }

    // "Who am I?" The React app will call this on page load to see if a session exists.
    [HttpGet("me")]
    public IActionResult Me()
    {
        // These values come from the cookie.
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var email = User.FindFirstValue(ClaimTypes.Email);
        return Ok(new { userId, email });
    }

    

    // One message for every failure that is not a lockout.
    private IActionResult InvalidCredentials() =>
        Problem(statusCode: StatusCodes.Status401Unauthorized, title: "Invalid email or password.");
}