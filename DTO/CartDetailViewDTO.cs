namespace project_ecommers.DTO
{
    public class CartDetailViewDTO
    {
        public int id { get; set; }
        public int Quantity { get; set; }

        // Product
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public decimal ProductPrice { get; set; }
        public string ProductImage { get; set; }
        public string Category { get; set; }

        // User
        public int UserId { get; set; }

        //public string Username { get; set; }

    }
}
