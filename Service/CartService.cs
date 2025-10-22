using project_ecommers.DTO;
using project_ecommers.Interface.IRepo;
using project_ecommers.Interface.IService;
using project_ecommers.Model;
using StructuresOfClassFunction.Interface.Repository;

namespace project_ecommers.Service
{
    public class CartService : ICartService
    {
        private readonly ICartRepo _cartRepository;
        private readonly IProRepo _productRepository;
        private readonly Interface.IRepo.IUserRepo _userRepository;
        private readonly ILogger<CartService> _logger;

        public CartService(ICartRepo cartRepository, ILogger<CartService> logger, IProRepo productRepository, Interface.IRepo.IUserRepo userRepository)
        {
            _cartRepository = cartRepository;
            _logger = logger;
            _productRepository = productRepository;
            _userRepository = userRepository;
        }

        public async Task<List<CartModel>> AddToCartAsync(AddToCartRequestDTO request)
        {
            try
            {
                _logger.LogInformation("AddToCartAsync started. UserId: {UserId}, ProductId: {ProductId}, Quantity: {Quantity}",
                    request.UserId, request.ProductId, request.Quantity);

                var existing = await _cartRepository.GetCartItemAsync(request.UserId, request.ProductId);

                if (existing != null)
                {
                    _logger.LogInformation("Product already exists in cart. Updating quantity. Old: {OldQty}, Add: {AddQty}",
                        existing.Quantity, request.Quantity);

                    existing.Quantity += request.Quantity;
                    await _cartRepository.UpdateCartItemAsync(existing);
                }
                else
                {
                    var newItem = new CartModel
                    {
                        UserId = request.UserId,
                        ProductId = request.ProductId,
                        Quantity = request.Quantity
                    };

                    _logger.LogInformation("Product not found in cart. Adding new item: {@NewItem}", newItem);

                    await _cartRepository.AddCartItemAsync(newItem);
                }

                var updatedCart = await _cartRepository.GetCartByUserAsync(request.UserId);

                _logger.LogInformation("Cart updated successfully. Total items: {Count}", updatedCart.Count);

                return updatedCart;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error occurred while adding product {ProductId} to cart for UserId {UserId}",
                    request.ProductId, request.UserId);

                // Có thể throw ra custom exception để controller bắt và trả về response hợp lý
                throw new ApplicationException("Failed to add to cart. Please try again later.", ex);
            }
         }

        public async Task<List<CartModel>> GetCartAsync(int userId)
        {
            return await _cartRepository.GetCartByUserAsync(userId);
        }

        public async Task<List<CartDetailViewDTO>> GetCartWithProductsByUserService(int userId)
        {
            try
            {
                // Lấy giỏ hàng của người dùng
                var carts = await _cartRepository.GetCartByUserAsync(userId);

                // Lấy chi tiết sản phẩm trong giỏ hàng
                var productIds = carts.Select(c => c.ProductId).Distinct();

                // Tối ưu: Lấy tất cả sản phẩm trong một lần truy vấn
                var products = await _productRepository.GetProductsByIdsAsync(productIds);

                // Tạo dictionary để tra cứu nhanh
                var userIds = carts.Select(c => c.UserId).Distinct();

                // Tối ưu: Lấy tất cả người dùng trong một lần truy vấn
                var users = await _userRepository.GetUsersByIdsAsync(userIds);
             


                return carts.Select(c =>
                {
                    var product = products.First(p => p.id == c.ProductId);
                    return new CartDetailViewDTO
                    {
                        id = c.Id,
                        Quantity = c.Quantity,
                        ProductId = product.id,
                        ProductName = product.name,
                        ProductPrice = product.price,
                        //ProductImage = product.ProductImages.Where(id),
                        ProductImage = product.MainImage,
                        //Category = product.category,
                        UserId = c.UserId,
                        //Username = c.User?.name,

                    };
                }).ToList();
            }
            catch (Exception e)
            {
                throw new NotImplementedException();
            }
        }

        public async Task<bool> RemoveFromCartAsync(int id)
        {
            try
            {
                // find cart item by id has exist in db
                var cartItem = await _cartRepository.GetCartByIdAsync(id);

                // if not exist return false
                if (cartItem == null) return false;

                // if exist remove it
                await _cartRepository.RemoveCartItemAsync(cartItem);
                await _cartRepository.SaveChangesAsync();
                return true;
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, "Error occurred while removing cart item with Id {CartItemId}", id);
                throw new ApplicationException("Failed to remove from cart. Please try again later.", ex);
            }
            
        }

        public Task<List<CartModel>> UpdateCartAsync(AddToCartRequestDTO request)
        {
            try
            {
                _logger.LogInformation("UpdateCartAsync started. UserId: {UserId}, ProductId: {ProductId}, Quantity: {Quantity}",
                 request.UserId, request.ProductId, request.Quantity);

                var existing =  _cartRepository.GetCartItemAsync(request.UserId, request.ProductId).Result;
                if (existing != null)
                {
                    _logger.LogInformation("Product exists in cart. Updating quantity to: {NewQty}", request.Quantity);
                    existing.Quantity = request.Quantity;
                    _cartRepository.UpdateCartItemAsync(existing).Wait();
                }
                else
                {
                    _logger.LogWarning("Product not found in cart for update. UserId: {UserId}, ProductId: {ProductId}",
                        request.UserId, request.ProductId);
                    throw new KeyNotFoundException("Cart item not found for update.");
                }
                var updatedCart = _cartRepository.GetCartByUserAsync(request.UserId);   
                return updatedCart;
            }
            catch (Exception e)
            {
                throw new NotImplementedException();

            }
        }
    }
}
