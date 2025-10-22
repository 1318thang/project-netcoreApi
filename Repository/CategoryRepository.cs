using Microsoft.EntityFrameworkCore;
using project_ecommers.Data;
using project_ecommers.Interface.IRepo;
using project_ecommers.Interface.IService;
using project_ecommers.Model;

namespace project_ecommers.Repository
{
    public class CategoryRepository : ICategoryAttributeRepo
    {
        private readonly AppDbContext _context;

        public CategoryRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<AttributeModel>> GetAttributesByCategoryAsync(string categoryName)
        {
            try
            {
                if (categoryName == null || categoryName == "")
                {
                    return new List<AttributeModel>();
                }
                var data = await _context.CategoryAttributes
                                .Where(ca => ca.CategoryName == categoryName)
                                .Include(ca => ca.Attribute)
                                .Select(ca => ca.Attribute)
                                .ToListAsync();
                return data;
            }
            catch (Exception ex)
            {
                // Log the exception (you can use a logging framework here)
                Console.WriteLine($"An error occurred: {ex.Message}");
                throw; // Re-throw the exception after logging it
            }
        }

        public async Task<List<CategoryAttributeModel>> GetCategoryName()
        {
            try
            {
                var data = await _context.CategoryAttributes
                    .Select(ca => ca.CategoryName) 
                    .Distinct()
                    .ToListAsync();
                if (data == null)
                {
                    return new List<CategoryAttributeModel>();
                }
                return data
                    .Select(name => new CategoryAttributeModel {CategoryName = name })
                    .ToList();
            }
            catch (Exception ex)
            {
                // Log the exception (you can use a logging framework here)
                Console.WriteLine($"An error occurred: {ex.Message}");
                throw; // Re-throw the exception after logging it
            }
        }
    }
}
