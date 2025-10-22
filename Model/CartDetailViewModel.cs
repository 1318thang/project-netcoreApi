
using project_ecommers.DTO;
namespace project_ecommers.Model
{
    public class CartDetailViewModel
    {
        public int CartId { get; set; }
        public int Quantity { get; set; }

        // Product
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public decimal ProductPrice { get; set; }
        public string ProductImage { get; set; }

        // User
        public int UserId { get; set; }
        public string Username { get; set; }
        public ProductModel Product { get; set; }

        public userModel User { get; set; }
    }
}
