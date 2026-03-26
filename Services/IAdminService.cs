using Backend.Entities;
using Backend.Models;

namespace Backend.Services;

public interface IAdminService
{
    Task<List<User>> ListAllUsers();
    Task<PaginatedList<User>> ListUsers(int pageIndex, int pageSize);
    Task<User?> QueryUserByNameAsync(string username);
    Task<User?> QueryUserAsync(Guid userId);
    Task<User?> AddUserAsync(AdminUserRequest request);
    Task<User?> ModifyUserAsync(Guid userId, AdminUserRequest request);
    Task<bool> DeleteUserAsync(Guid userId);
}