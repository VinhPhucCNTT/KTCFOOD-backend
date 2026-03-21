namespace Backend.Controllers;

using Backend.Entities;
using Backend.Models;
using Backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

//[Authorize(Roles = "Admin")]
[Route("api/admin")]
[ApiController]
public class AdminController(IAdminService adminUserService) : ControllerBase
{
    [HttpGet("users")]
    public async Task<IActionResult> ListAll()
    {
        var users = await adminUserService.ListAllUsers();
        return Ok(users);
    }

    [HttpGet("users/{pageIndex:int}/{pageSize:int}")]
    public async Task<ActionResult<PaginatedList<User>>> ListPaginate(int pageIndex, int pageSize)
    {
        if (pageIndex > pageSize)
            return BadRequest("Invalid parameters.");

        var list = await adminUserService.ListUsers(pageIndex, pageSize);
        return Ok(list);
    }

    [HttpGet("users/name/{username}")]
    public async Task<ActionResult<User>> QueryUserByName(string username)
    {
        var user = await adminUserService.QueryUserByNameAsync(username);
        if (user is null)
            return BadRequest("User does not exist");

        return Ok(user);
    }

    [HttpGet("users/{userId:guid}")]
    public async Task<ActionResult<User>> GetUser(Guid userId)
    {
        var user = await adminUserService.QueryUserAsync(userId);
        if (user is null)
            return BadRequest("User does not exist");

        return Ok(user);
    }

    [HttpPut("users")]
    public async Task<ActionResult<User>> AddUser(AdminUserDto request)
    {
        var guid = await adminUserService.QueryUserByNameAsync(request.Username);
        if (guid is not null)
            return BadRequest("User already exists.");

        var user = await adminUserService.AddUserAsync(request);
        return Ok(user);
    }

    [HttpDelete("users/{userId:guid}")]
    public async Task<ActionResult<bool>> DeleteUser(Guid userId)
    {
        var result = await adminUserService.DeleteUserAsync(userId);
        return result;
    }

    [HttpPost("users/{userId:guid}/modify")]
    public async Task<ActionResult<User>> ModifyUser(Guid userId, AdminUserDto request)
    {
        var user = await adminUserService.ModifyUserAsync(userId, request);
        if (user is null)
            return BadRequest("User does not exist.");

        return Ok(user);
    }
}