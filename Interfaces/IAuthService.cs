using GadgetHub.Api.DTOs;
using GadgetHub.Api.Models;

namespace GadgetHub.Api.Interfaces
{
    public interface IAuthService
    {
        Task<LoginResponse?> LoginAsync(LoginRequest request);
        Task<UserResponse?> RegisterAsync(RegisterRequest request);
        Task<UserResponse?> GetUserByIdAsync(int userId);
        Task<UserResponse?> GetUserByEmailAsync(string email);
        Task<UserResponse?> UpdateUserAsync(int userId, RegisterRequest request);
        Task<bool> ValidateTokenAsync(string token);
        string GenerateJwtToken(User user);
        int? GetUserIdFromToken(string token);
    }
}
