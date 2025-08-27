using System.Threading.Tasks;
using BCrypt.Net;
using MemberManagement.Models;

namespace MemberManagement.Services
{
    public class AuthService : IAuthService
    {
        private readonly IDataService _dataService;

        public AuthService(IDataService dataService)
        {
            _dataService = dataService;
        }

        public async Task<(bool success, User user)> ValidateUserAsync(string username, string password)
        {
            var user = await _dataService.GetUserByUsernameAsync(username);
            if (user == null)
            {
                return (false, null);
            }

            bool isValid = VerifyPassword(password, user.PasswordHash);
            return (isValid, isValid ? user : null);
        }

        public async Task<bool> ChangePasswordAsync(string userId, string currentPassword, string newPassword)
        {
            var user = await _dataService.GetUserByIdAsync(userId);
            if (user == null || !VerifyPassword(currentPassword, user.PasswordHash))
            {
                return false;
            }

            user.PasswordHash = HashPassword(newPassword);
            return await _dataService.UpdateUserAsync(user);
        }

        public string HashPassword(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password, BCrypt.Net.BCrypt.GenerateSalt(12));
        }

        public bool VerifyPassword(string password, string passwordHash)
        {
            try
            {
                return BCrypt.Net.BCrypt.Verify(password, passwordHash);
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> IsUserInRoleAsync(string userId, UserRole role)
        {
            var user = await _dataService.GetUserByIdAsync(userId);
            return user?.Role == role;
        }

        public async Task<bool> IsSuperAdminAsync(string userId)
        {
            return await IsUserInRoleAsync(userId, UserRole.SuperAdmin);
        }

        public async Task<bool> IsAdminAsync(string userId)
        {
            var user = await _dataService.GetUserByIdAsync(userId);
            return user?.Role == UserRole.Admin || user?.Role == UserRole.SuperAdmin;
        }
    }
}