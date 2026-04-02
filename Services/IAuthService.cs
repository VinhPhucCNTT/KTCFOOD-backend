using Backend.Entities;
using Backend.Models;

namespace Backend.Services;

public interface IAuthService
{
    Task<User?> RegisterAsync(UserRequest request, string role);
    Task<string?> LoginAsync(UserRequest request);
}