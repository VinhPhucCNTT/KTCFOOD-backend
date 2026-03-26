namespace Backend.Controllers;

using Backend.Entities;
using Backend.Models;
using Backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[Route("api/auth")]
[ApiController]
public class AuthController(IAuthService authService) : ControllerBase
{
    [HttpPost("register")]
    public async Task<ActionResult<User>> Register(UserRequest request)
    {
        var user = await authService.RegisterAsync(request);
        if (user is null)
            return BadRequest("User already exists.");

        return Ok(user);
    }

    [HttpPost("login")]
    public async Task<ActionResult<string>> Login(UserRequest request)
    {
        var token = await authService.LoginAsync(request);
        if (token is null)
            return BadRequest("Invalid username or password.");

        return Ok(token);
    }

#if DEBUG
    [Authorize]
    [HttpGet("auth-test")]
    public IActionResult AuthenticationTest()
    {
        return Ok($"You are currently authenticated!");
    }

    [Authorize(Roles = "Admin")]
    [HttpGet("admin-test")]
    public IActionResult AuthenticationTestAdmin()
    {
        return Ok($"Authenticated as Admin!");
    }
#endif
}