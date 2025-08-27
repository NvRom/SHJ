using System;

namespace MemberManagement.Models
{
    public class AuditLog
    {
        public string Id { get; set; }
        public string UserId { get; set; }
        public string Username { get; set; }
        public string Action { get; set; }
        public string Details { get; set; }
        public string IpAddress { get; set; }
        public DateTime CreatedAt { get; set; }

        // Additional properties for better auditing
        public string EntityId { get; set; }        // The ID of the affected entity (e.g., Member ID)
        public string EntityType { get; set; }      // The type of entity (e.g., "Member", "User")
        public string OldValues { get; set; }       // JSON string of old values (for updates)
        public string NewValues { get; set; }       // JSON string of new values (for updates)

        public AuditLog()
        {
            Id = Guid.NewGuid().ToString();
            CreatedAt = DateTime.Now;
        }
    }
}