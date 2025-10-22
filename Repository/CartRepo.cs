using Microsoft.EntityFrameworkCore;
using project_ecommers.Data;
using project_ecommers.Interface.IRepo;
using project_ecommers.Model;
using StructuresOfClassFunction.Models;


namespace project_ecommers.Repository
{
    public class CartRepo : ICartRepo
    {
        private readonly AppDbContext _context;
        private readonly ILogger<CartRepo> _logger;
        public CartRepo(AppDbContext context, ILogger<CartRepo> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<CartModel?> GetCartItemAsync(int userId, int productId)
        {
            return await _context.Cart
                .FirstOrDefaultAsync(c => c.UserId == userId && c.ProductId == productId);
        }

        public async Task<List<CartModel>> GetCartByUserAsync(int userId)
        {
            try
            {

                return await _context.Cart
                   .Where(c => c.UserId == userId)
                   .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while retrieving cart for UserId: {UserId}", userId);
                throw;
            }
        }

        public async Task AddCartItemAsync(CartModel item)
        {
            try
            {
                _logger.LogInformation("Adding new cart item. UserId: {UserId}, ProductId: {ProductId}, Quantity: {Quantity}",
                    item.UserId, item.ProductId, item.Quantity);

                await _context.Cart.AddAsync(item);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Cart item added successfully. ItemId: {ItemId}", item.Id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error while adding cart item. UserId: {UserId}, ProductId: {ProductId}",
                    item.UserId, item.ProductId);

                throw; // ném lỗi ra service để xử lý tiếp
            }
        }

        public async Task UpdateCartItemAsync(CartModel item)
        {
            try
            {
                _logger.LogInformation("Updating cart item. ItemId: {ItemId}, NewQuantity: {Quantity}",
                    item.Id, item.Quantity);

                _context.Cart.Update(item);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Cart item updated successfully. ItemId: {ItemId}", item.Id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error while updating cart item. ItemId: {ItemId}, UserId: {UserId}, ProductId: {ProductId}",
                    item.Id, item.UserId, item.ProductId);

                throw;
            }
        }

        public Task RemoveCartItemAsync(CartModel item)
        {
            try
            {
                _context.Cart.Remove(item);
                return Task.CompletedTask;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error while removing cart item. ItemId: {ItemId}, UserId: {UserId}, ProductId: {ProductId}",
                    item.Id, item.UserId, item.ProductId);
                throw;
            }

        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }

        public async Task<List<CartDetailViewModel>> GetCartWithProductsByUser(int userId)
        {
            var result = await _context.Cart
                 .Where(c => c.UserId == userId)
                 .Select(c => new CartDetailViewModel
                 {
                     CartId = c.Id,
                     Quantity = c.Quantity,
                     ProductId = c.Product.id,
                     ProductName = c.Product.name,
                     ProductPrice = c.Product.price,
                     //ProductImage = c.Product.ProductImages.Where(i => i.IsMain == true),
                     UserId = c.User.Id,
                     Username = c.User.name
                 })
                 .AsNoTracking()
                 .ToListAsync();

            return result;
        }

        public async Task<CartModel> GetCartByIdAsync(int cartId)
        {
            try
            {

                var result = await _context.Cart
                   .FirstOrDefaultAsync(c => c.Id == cartId);
                if (result == null) return null;
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while retrieving cart for UserId: {CartId}",cartId);
                throw;
            }
        }
    }
}
