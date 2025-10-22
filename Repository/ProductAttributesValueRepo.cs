using Microsoft.EntityFrameworkCore;
using project_ecommers.Data;
using project_ecommers.Interface.IRepo;
using project_ecommers.Model;
using StructuresOfClassFunction.Models;

namespace project_ecommers.Repository
{
    public class ProductAttributesValueRepo : IProductAttributeValuesRepo
    {
        public readonly AppDbContext _context;
        public ProductAttributesValueRepo(AppDbContext context) {
            _context = context;
        }
        public async Task AddProAttributeAsync(int productId, List<ProductAttributeValuesModel> attributes)
        {
            try
            {
                if (attributes == null || attributes.Count == 0) return ;
                // Gán ProductId 1 lần cho tất cả
                attributes.ForEach(a => a.ProductId = productId);
                // Thêm nhiều bản ghi cùng lúc
                await _context.ProductAttributeValues.AddRangeAsync(attributes);
                // Lưu thay đổi vào cơ sở dữ liệu
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                // Log the exception (you can use a logging framework here)
                Console.WriteLine($"An error occurred: {ex.Message}");
                throw; // Re-throw the exception after logging it
            }
        }

        public async Task<ColorProduct> ListColorProduct()
        {
            try
            {
                 var query =  await (from a in _context.Attributes
                                     join b in _context.ProductAttributeValues
                                     on a.Id equals b.AttributeId
                                     where a.Name == "Color"
                                     select b.Value)
                                     .Distinct()
                                     .ToListAsync();
                return new ColorProduct { Colors = query };
            }
            catch (Exception ex) { 
                Console.WriteLine( ex.Message );
                throw ;
            }
        }
        public Task UpdateProAttributeAsync(int proId, List<ProductAttributeValuesModel> attributes)
        {
            throw new NotImplementedException();
        }
    }
}
