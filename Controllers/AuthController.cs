namespace Backend.Controllers;

using Backend.Entities;
using Backend.Models;
using Backend.Services;
using Backend.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[Route("api/auth")]
[ApiController]
public class AuthController(IAuthService authService, AppDbContext dbContext) : ControllerBase
{
    [HttpPost("register")]
    public async Task<ActionResult<User>> Register(UserRequest request, string role)
    {
        var transaction = await dbContext.Database.BeginTransactionAsync();
        var user = await authService.RegisterAsync(request, role);
        if (user is null)
        {
            await transaction.RollbackAsync();
            return BadRequest("Cannot register.");
        }

        await transaction.CommitAsync();
        return Ok(user);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(UserRequest request)
    {
        var response = await authService.LoginAsync(request);
        if (response is null)
            return BadRequest("Invalid login request.");

        return Ok(response);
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