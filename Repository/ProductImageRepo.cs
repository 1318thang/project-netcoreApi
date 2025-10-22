using Microsoft.EntityFrameworkCore;
using project_ecommers.Data;
using project_ecommers.Interface.IRepo;
using project_ecommers.Model;

namespace project_ecommers.Repository
{
    public class ProductImageRepo : IProductImages
    {
        private readonly AppDbContext _context;
        public ProductImageRepo(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<ProductImages>> GetImagesByIdsAsync(IEnumerable<int> imageIds)
        {
            try
            {
                return await _context.ProductImages
                  .Where(pi => imageIds.Contains(pi.id))
                  .ToListAsync();
            }
            catch (Exception e)
            {
                throw;
            }
        }
    }
}
