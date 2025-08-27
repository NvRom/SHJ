namespace MemberManagement.Models
{
    public enum Season
    {
        Season9 = 9,
        Season10 = 10
    }

    public enum Season9Group
    {
        大荒,
        晴,
        鹤,
        能
    }

    public enum Season10Group
    {
        // TODO: Add Season 10 groups when available
    }

    public static class SeasonExtensions
    {
        public static string[] GetGroupsBySeasonNumber(int seasonNumber)
        {
            return seasonNumber switch
            {
                9 => Enum.GetNames(typeof(Season9Group)),
                10 => Enum.GetNames(typeof(Season10Group)),
                _ => Array.Empty<string>()
            };
        }
    }
}