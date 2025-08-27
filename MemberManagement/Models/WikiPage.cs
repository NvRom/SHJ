using System;

namespace MemberManagement.Models
{
    public enum WikiCategory
    {
        开荒,
        演武,
        阵容推荐
    }

    public class WikiPage
    {
        public string Id { get; set; }
        public WikiCategory Category { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; }
        public string LastModifiedBy { get; set; }
        public DateTime? LastModifiedAt { get; set; }

        public WikiPage()
        {
            Id = Guid.NewGuid().ToString();
            Title = string.Empty;
            Content = string.Empty;
            CreatedBy = "System";
            LastModifiedBy = "System";
            CreatedAt = DateTime.Now;
        }
    }
}