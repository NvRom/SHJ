using System.Collections.Generic;
using System.Threading.Tasks;
using MemberManagement.Models;

namespace MemberManagement.Services
{
    public interface IDataService
    {
        // User operations
        Task<User> GetUserByUsernameAsync(string username);
        Task<User> GetUserByIdAsync(string id);
        Task<List<User>> GetAllUsersAsync();
        Task<bool> CreateUserAsync(User user);
        Task<bool> UpdateUserAsync(User user);
        Task<bool> DeleteUserAsync(string id);

        // Member operations
        Task<List<Member>> GetAllMembersAsync();
        Task<Member> GetMemberByIdAsync(string id);
        Task<bool> CreateMemberAsync(Member member);
        Task<bool> UpdateMemberAsync(Member member);
        Task<bool> DeleteMemberAsync(string id);

        // Audit operations
        Task<List<AuditLog>> GetAuditLogsAsync();
        Task<bool> CreateAuditLogAsync(AuditLog log);
        Task<List<AuditLog>> GetAuditLogsByUserAsync(string userId);

        // Statistics
        Task<int> GetTotalMembersCountAsync();
        Task<int> GetActiveMembersCountAsync();

        // Wiki operations
        Task<List<WikiPage>> GetAllWikiPagesAsync();
        Task<List<WikiPage>> GetWikiPagesByCategoryAsync(WikiCategory category);
        Task<WikiPage> GetWikiPageByIdAsync(string id);
        Task<bool> CreateWikiPageAsync(WikiPage page);
        Task<bool> UpdateWikiPageAsync(WikiPage page);
        Task<bool> DeleteWikiPageAsync(string id);
    }
}