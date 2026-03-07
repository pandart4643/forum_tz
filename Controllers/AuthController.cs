using ForumApi.DTO;
using ForumApi.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ForumApi.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly AuthService _auth;
    public AuthController(AuthService auth) => _auth = auth;

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest req)
    {
            var user = await _auth.Register(req.Email, req.Password, req.Name);
            return Ok(new { user.Id, user.Email, user.Name, Role = user.Role.ToString() });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest req)
    {
            var user = await _auth.ValidateCredentials(req.Email, req.Password);

            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new(ClaimTypes.Email, user.Email),
                new(ClaimTypes.Name, user.Name),
                new(ClaimTypes.Role, user.Role.ToString())
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(identity));

            return Ok(new { user.Id, user.Email, user.Name, Role = user.Role.ToString() });
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync();
        return NoContent();
    }

    [HttpGet("me")]
    public IActionResult Me()
    {
        if (!User.Identity?.IsAuthenticated ?? true) return Unauthorized();

        return Ok(new MeResponse(
            Id: User.FindFirstValue(ClaimTypes.NameIdentifier)!,
            Email: User.FindFirstValue(ClaimTypes.Email)!,
            Name: User.FindFirstValue(ClaimTypes.Name)!,
            Role: User.FindFirstValue(ClaimTypes.Role)!
        ));
    }
}