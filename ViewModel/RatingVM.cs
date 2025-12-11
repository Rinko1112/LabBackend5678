using System.Collections.Generic;

namespace ServerGame106.ViewModel
{
    public class RatingVM
    {
        public string NameRegion { get; set; } = string.Empty;
        public List<UserResultSum> UserResultSums { get; set; } = new();
    }

    public class UserResultSum
    {
        public string UserName { get; set; } = string.Empty;
        public int SumScore { get; set; }
        public int SumLevel { get; set; }
    }
}
