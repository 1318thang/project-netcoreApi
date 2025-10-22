using StructuresOfClassFunction.Models;

namespace project_ecommers.Model
{
    public class CartModel
    {
       

        public int Id { get; set; }

        //public string name { get; set; }

        public int UserId { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }

        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public userModel User { get; set; }       // navigation
        public ProductModel Product { get; set; } // navigation
    }
}
