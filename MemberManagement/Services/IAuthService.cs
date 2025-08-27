using System.Threading.Tasks;
using MemberManagement.Models;

namespace MemberManagement.Services
{
    public interface IAuthService
    {
        Task<(bool success, User user)> ValidateUserAsync(string username, string password);
        Task<bool> ChangePasswordAsync(string userId, string currentPassword, string newPassword);
        string HashPassword(string password);
        bool VerifyPassword(string password, string passwordHash);
        Task<bool> IsUserInRoleAsync(string userId, UserRole role);
        Task<bool> IsSuperAdminAsync(string userId);
        Task<bool> IsAdminAsync(string userId);
    }
}