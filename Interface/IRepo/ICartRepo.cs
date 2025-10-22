using project_ecommers.Model;

using StructuresOfClassFunction.Models;

namespace project_ecommers.Interface.IRepo
{
    public interface ICartRepo
    {
        Task<CartModel?> GetCartItemAsync(int userId, int productId);
        Task<List<CartModel>> GetCartByUserAsync(int userId);
        Task<CartModel> GetCartByIdAsync(int cartId);
        Task AddCartItemAsync(CartModel item);
        Task UpdateCartItemAsync(CartModel item);
        Task RemoveCartItemAsync(CartModel item);
        Task SaveChangesAsync();
        Task<List<CartDetailViewModel>> GetCartWithProductsByUser(int userId);


    }
}
