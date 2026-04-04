using Backend.Entities;
using Backend.Models;

namespace Backend.Services;

public interface IAuthService
{
    Task<LoginResponse?> LoginAsync(UserRequest request);
    Task<User?> RegisterAsync(UserRequest request, string role);
}