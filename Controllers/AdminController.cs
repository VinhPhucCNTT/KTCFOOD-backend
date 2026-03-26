namespace Backend.Controllers;

using Backend.Entities;
using Backend.Models;
using Backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[Authorize(Roles = "Admin")]
[Route("api/admin")]
[ApiController]
public class AdminController(IAdminService adminUserService) : ControllerBase
{
    private readonly IAdminService _adminUserService = adminUserService;

    [HttpGet("users")]
    public async Task<IActionResult> ListAll()
    {
        var users = await _adminUserService.ListAllUsers();
        return Ok(users);
    }

    [HttpGet("users/{pageIndex:int}/{pageSize:int}")]
    public async Task<ActionResult<PaginatedList<User>>> ListPaginate(int pageIndex, int pageSize)
    {
        if (pageIndex > pageSize)
            return BadRequest("Invalid parameters.");

        var list = await _adminUserService.ListUsers(pageIndex, pageSize);
        return Ok(list);
    }

    [HttpGet("users/name/{username}")]
    public async Task<ActionResult<User>> QueryUserByName(string username)
    {
        var user = await _adminUserService.QueryUserByNameAsync(username);
        if (user is null)
            return BadRequest("User does not exist");

        return Ok(user);
    }

    [HttpGet("users/{userId:guid}")]
    public async Task<ActionResult<User>> GetUser(Guid userId)
    {
        var user = await _adminUserService.QueryUserAsync(userId);
        if (user is null)
            return BadRequest("User does not exist");

        return Ok(user);
    }

    [HttpPut("users")]
    public async Task<ActionResult<User>> AddUser(AdminUserRequest request)
    {
        var guid = await _adminUserService.QueryUserByNameAsync(request.Username);
        if (guid is not null)
            return BadRequest("User already exists.");

        var user = await _adminUserService.AddUserAsync(request);
        return Ok(user);
    }

    [HttpDelete("users/{userId:guid}")]
    public async Task<ActionResult<bool>> DeleteUser(Guid userId)
    {
        var result = await _adminUserService.DeleteUserAsync(userId);
        return result;
    }

    [HttpPost("users/{userId:guid}/modify")]
    public async Task<ActionResult<User>> ModifyUser(Guid userId, AdminUserRequest request)
    {
        var user = await _adminUserService.ModifyUserAsync(userId, request);
        if (user is null)
            return BadRequest("User does not exist.");

        return Ok(user);
    }
}