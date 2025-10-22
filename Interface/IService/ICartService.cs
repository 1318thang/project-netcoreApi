using project_ecommers.DTO;
using project_ecommers.Model;

namespace project_ecommers.Interface.IService
{
    public interface ICartService
    {
        Task<List<CartModel>> AddToCartAsync(AddToCartRequestDTO request);
        Task<List<CartModel>> UpdateCartAsync(AddToCartRequestDTO request);
        Task<List<CartModel>> GetCartAsync(int userId);
        Task<bool> RemoveFromCartAsync(int id);
        Task<List<CartDetailViewDTO>> GetCartWithProductsByUserService(int userId);
        
    }
}
