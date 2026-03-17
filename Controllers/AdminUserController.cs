namespace Backend.Controllers;

using Backend.Entities;
using Backend.Models;
using Backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

// [Authorize(Roles = "Admin")]
[Route("api/admin/users")]
[ApiController]
public class AdminUserController(IAdminUserService adminUserService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> ListAll()
    {
        var users = await adminUserService.ListAllUsers();
        return Ok(users);
    }

    [HttpGet("{pageIndex:int}/{pageSize:int}")]
    public async Task<ActionResult<PaginatedList<User>>> ListPaginated(int pageIndex, int pageSize)
    {
        if (pageIndex > pageSize)
            return BadRequest("Invalid parameters.");

        var list = await adminUserService.ListUsers(pageIndex, pageSize);
        return Ok(list);
    }

    [HttpGet("name/{username}")]
    public async Task<ActionResult<User>> QueryUserByName(string username)
    {
        var user = await adminUserService.QueryUserByNameAsync(username);
        if (user is null)
            return BadRequest("User does not exist");

        return Ok(user);
    }

    [HttpGet("{userId:guid}")]
    public async Task<ActionResult<User>> GetUser(Guid userId)
    {
        var user = await adminUserService.QueryUserAsync(userId);
        if (user is null)
            return BadRequest("User does not exist");

        return Ok(user);
    }

    [HttpPut]
    public async Task<ActionResult<User>> AddUser(AdminUserDto request)
    {
        var guid = await adminUserService.QueryUserByNameAsync(request.Username);
        if (guid is not null)
            return BadRequest("User already exists.");

        var user = await adminUserService.AddUserAsync(request);
        return Ok(user);
    }

    [HttpDelete("{userId:guid}")]
    public async Task<ActionResult<bool>> DeleteUser(Guid userId)
    {
        var result = await adminUserService.DeleteUserAsync(userId);
        return result;
    }

    [HttpPost("{userId:guid}/modify")]
    public async Task<ActionResult<User>> ModifyUser(Guid userId, AdminUserDto request)
    {
        var user = await adminUserService.ModifyUserAsync(userId, request);
        if (user is null)
            return BadRequest("User does not exist.");

        return Ok(user);
    }
}