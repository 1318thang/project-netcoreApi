using project_ecommers.Model; // ✅ đúng

namespace project_ecommers.Model
{
    public class RefreshTokenModel
    {
        public int Id { get; set; }
        public string Token { get; set; }
        public DateTime ExpiresAt { get; set; }
        public DateTime CreatedAt { get; set; }

        // FK
        public int UserId { get; set; }
        public userModel User { get; set; }
    }
}
