using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LiteDB;
using MemberManagement.Models;

namespace MemberManagement.Services
{
    public class LiteDbDataService : IDataService
    {
        private readonly string _dbPath;
        private readonly string _connectionString;

        public LiteDbDataService(string dbPath = "Data/MemberManagement.db")
        {
            _dbPath = dbPath;
            _connectionString = $"Filename={_dbPath};Connection=shared";
        }

        private LiteDatabase GetDatabase()
        {
            return new LiteDatabase(_connectionString);
        }

        // User operations
        public async Task<List<User>> GetAllUsersAsync()
        {
            using (var db = GetDatabase())
            {
                var users = db.GetCollection<User>("users");
                return await Task.FromResult(users.FindAll().ToList());
            }
        }

        public async Task<User> GetUserByUsernameAsync(string username)
        {
            using (var db = GetDatabase())
            {
                var users = db.GetCollection<User>("users");
                return await Task.FromResult(users.FindOne(x => x.Username == username));
            }
        }

        public async Task<User> GetUserByIdAsync(string id)
        {
            using (var db = GetDatabase())
            {
                var users = db.GetCollection<User>("users");
                return await Task.FromResult(users.FindById(id));
            }
        }

        public async Task<bool> CreateUserAsync(User user)
        {
            using (var db = GetDatabase())
            {
                var users = db.GetCollection<User>("users");
                try
                {
                    users.Insert(user.Id, user);
                    return await Task.FromResult(true);
                }
                catch
                {
                    return await Task.FromResult(false);
                }
            }
        }

        public async Task<bool> UpdateUserAsync(User user)
        {
            using (var db = GetDatabase())
            {
                var users = db.GetCollection<User>("users");
                return await Task.FromResult(users.Update(user.Id, user));
            }
        }

        public async Task<bool> DeleteUserAsync(string id)
        {
            using (var db = GetDatabase())
            {
                var users = db.GetCollection<User>("users");
                return await Task.FromResult(users.Delete(id));
            }
        }

        // Member operations
        public async Task<List<Member>> GetAllMembersAsync()
        {
            using (var db = GetDatabase())
            {
                var members = db.GetCollection<Member>("members");
                return await Task.FromResult(members.FindAll().ToList());
            }
        }

        public async Task<Member> GetMemberByIdAsync(string id)
        {
            using (var db = GetDatabase())
            {
                var members = db.GetCollection<Member>("members");
                return await Task.FromResult(members.FindById(id));
            }
        }

        public async Task<bool> CreateMemberAsync(Member member)
        {
            using (var db = GetDatabase())
            {
                var members = db.GetCollection<Member>("members");
                try
                {
                    members.Insert(member.Id, member);
                    return await Task.FromResult(true);
                }
                catch
                {
                    return await Task.FromResult(false);
                }
            }
        }

        public async Task<bool> UpdateMemberAsync(Member member)
        {
            using (var db = GetDatabase())
            {
                var members = db.GetCollection<Member>("members");
                return await Task.FromResult(members.Update(member.Id, member));
            }
        }

        public async Task<bool> DeleteMemberAsync(string id)
        {
            using (var db = GetDatabase())
            {
                var members = db.GetCollection<Member>("members");
                return await Task.FromResult(members.Delete(id));
            }
        }

        // Audit operations
        public async Task<List<AuditLog>> GetAuditLogsAsync()
        {
            using (var db = GetDatabase())
            {
                var logs = db.GetCollection<AuditLog>("auditLogs");
                return await Task.FromResult(logs.FindAll().OrderByDescending(x => x.CreatedAt).ToList());
            }
        }

        public async Task<bool> CreateAuditLogAsync(AuditLog log)
        {
            using (var db = GetDatabase())
            {
                var logs = db.GetCollection<AuditLog>("auditLogs");
                try
                {
                    logs.Insert(log.Id, log);
                    return await Task.FromResult(true);
                }
                catch
                {
                    return await Task.FromResult(false);
                }
            }
        }

        public async Task<List<AuditLog>> GetAuditLogsByUserAsync(string userId)
        {
            using (var db = GetDatabase())
            {
                var logs = db.GetCollection<AuditLog>("auditLogs");
                return await Task.FromResult(logs.Find(x => x.UserId == userId)
                    .OrderByDescending(x => x.CreatedAt)
                    .ToList());
            }
        }

        // Statistics
        public async Task<int> GetTotalMembersCountAsync()
        {
            using (var db = GetDatabase())
            {
                var members = db.GetCollection<Member>("members");
                return await Task.FromResult(members.Count());
            }
        }

        public async Task<int> GetActiveMembersCountAsync()
        {
            using (var db = GetDatabase())
            {
                var members = db.GetCollection<Member>("members");
                return await Task.FromResult(members.Count(x => x.IsActive));
            }
        }

        // Wiki operations
        public async Task<List<WikiPage>> GetAllWikiPagesAsync()
        {
            using (var db = GetDatabase())
            {
                var pages = db.GetCollection<WikiPage>("wikiPages");
                return await Task.FromResult(pages.FindAll().ToList());
            }
        }

        public async Task<List<WikiPage>> GetWikiPagesByCategoryAsync(WikiCategory category)
        {
            using (var db = GetDatabase())
            {
                var pages = db.GetCollection<WikiPage>("wikiPages");
                return await Task.FromResult(pages.Find(x => x.Category == category).ToList());
            }
        }

        public async Task<WikiPage> GetWikiPageByIdAsync(string id)
        {
            using (var db = GetDatabase())
            {
                var pages = db.GetCollection<WikiPage>("wikiPages");
                return await Task.FromResult(pages.FindById(id));
            }
        }

        public async Task<bool> CreateWikiPageAsync(WikiPage page)
        {
            using (var db = GetDatabase())
            {
                var pages = db.GetCollection<WikiPage>("wikiPages");
                try
                {
                    pages.Insert(page.Id, page);
                    return await Task.FromResult(true);
                }
                catch
                {
                    return await Task.FromResult(false);
                }
            }
        }

        public async Task<bool> UpdateWikiPageAsync(WikiPage page)
        {
            using (var db = GetDatabase())
            {
                var pages = db.GetCollection<WikiPage>("wikiPages");
                return await Task.FromResult(pages.Update(page.Id, page));
            }
        }

        public async Task<bool> DeleteWikiPageAsync(string id)
        {
            using (var db = GetDatabase())
            {
                var pages = db.GetCollection<WikiPage>("wikiPages");
                return await Task.FromResult(pages.Delete(id));
            }
        }
    }
}