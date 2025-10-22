namespace project_ecommers.Model
{
    public class userModel
    {
        public int Id { get; set; }
        public string name { get; set; }
        public Guid? UserCode { get; set; }
        public string email { get; set; }
        public string role { get; set; }
        public string passwordHash { get; set; }
        public DateTime create_at { get; set; } = DateTime.UtcNow;

        public ICollection<RefreshTokenModel> RefreshTokens { get; set; } = new List<RefreshTokenModel>();
    }
}
