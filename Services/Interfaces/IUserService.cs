using System.Threading.Tasks;
using LMS.Models;

namespace LMS.Services.Interfaces
{
    public interface IUserService
    {
        Task<User?> ValidateUserAsync(string username, string password);
        Task<User?> RegisterUserAsync(string username, string password, string role);
        Task<User?> GetUserByIdAsync(int userId);
        Task<bool> UserExistsAsync(string username);
        Task<System.Collections.Generic.List<User>> GetAllUsersAsync();
        Task UpdateUserAsync(User user, string? newPassword);
        Task DeleteUserAsync(int userId);
    }
}
