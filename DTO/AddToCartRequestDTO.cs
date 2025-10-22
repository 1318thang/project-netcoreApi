using project_ecommers.Model;

namespace project_ecommers.DTO
{
    public class AddToCartRequestDTO
    {
        public int CartId { get; set; } // Optional: Include if updating an existing cart item
        public int UserId { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }

     
    }
}
