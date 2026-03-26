using Backend.Data;
using Backend.Entities;
using Backend.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Backend.Services;

public class AdminService(AppDbContext context) : IAdminService
{

    public async Task<List<User>> ListAllUsers()
    {
        var users = await context.Users.ToListAsync();
        return users;
    }

    public async Task<PaginatedList<User>> ListUsers(int pageIndex, int pageSize)
    {
        var list = await PaginatedList<User>.CreateAsync(context.Users, pageIndex, pageSize);
        return list;
    }

    public async Task<User?> QueryUserByNameAsync(string username)
    {
        var user = await context.Users.FirstOrDefaultAsync(u => u.Username == username);
        return user;
    }

    public async Task<User?> QueryUserAsync(Guid userId)
    {
        var user = await context.Users.FirstOrDefaultAsync(u => u.UserId == userId);
        return user;
    }

    public async Task<User?> AddUserAsync(AdminUserRequest request)
    {
        if (await context.Users.AnyAsync(u => u.Username == request.Username))
            return null;

        var user = new User();
        var hashedPassword = new PasswordHasher<User>()
            .HashPassword(user, request.Password);

        user.Username = request.Username;
        user.PasswordHash = hashedPassword;
        user.Role = request.Role;

        context.Users.Add(user);
        await context.SaveChangesAsync();

        return user;
    }

    public async Task<User?> ModifyUserAsync(Guid userId, AdminUserRequest request)
    {
        var user = await context.Users.FindAsync(userId);
        if (user == null)
            return null;

        var newHashedPassword = new PasswordHasher<User>()
            .HashPassword(user, request.Password);

        user.Username = request.Username;
        user.PasswordHash = newHashedPassword;
        user.Role = request.Role;

        await context.SaveChangesAsync();

        return user;
    }

    public async Task<bool> DeleteUserAsync(Guid userId)
    {
        var user = await context.Users.FirstOrDefaultAsync(u => u.UserId == userId);
        if (user == null) return false;

        context.Users.Remove(user);
        await context.SaveChangesAsync();

        return true;
    }
}