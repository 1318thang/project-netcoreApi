namespace project_ecommers.DTO
{
    public class UserView
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int UserCode { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
