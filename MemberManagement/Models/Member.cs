using System;
using System.Text.RegularExpressions;

namespace MemberManagement.Models
{
    public class Member
    {
        public string Id { get; set; }
        public string MemberId { get; set; } // 11位数字ID
        public string Name { get; set; }
        public MemberRole Role { get; set; }
        public Season Season { get; set; }
        public string Group { get; set; }
        public bool IsActive { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; }
        public string LastModifiedBy { get; set; }
        public DateTime? LastModifiedAt { get; set; }

        public Member()
        {
            Id = Guid.NewGuid().ToString();
            CreatedAt = DateTime.Now;
            CreatedBy = "System";  // 默认值，将在控制器中被覆盖
            LastModifiedBy = "System";  // 默认值，将在控制器中被覆盖
            IsActive = true;
            Season = Season.Season10; // Default to latest season
        }

        public string[] GetAvailableGroups()
        {
            return SeasonExtensions.GetGroupsBySeasonNumber((int)Season);
        }

        public bool IsValidGroup()
        {
            var availableGroups = GetAvailableGroups();
            return availableGroups.Contains(Group);
        }

        public bool IsValidMemberId()
        {
            if (string.IsNullOrEmpty(MemberId))
                return false;

            // 检查是否为11位数字
            return Regex.IsMatch(MemberId, @"^\d{11}$");
        }
    }
}