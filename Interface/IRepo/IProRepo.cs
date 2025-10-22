using project_ecommers.Model;
using StructuresOfClassFunction.DTO;
using StructuresOfClassFunction.Interface.Repository;
using StructuresOfClassFunction.Models;

namespace project_ecommers.Interface.IRepo
{
    public interface IProRepo 
    {
        Task<IEnumerable<ProductModel>> GetAll();
        Task<ProductModel> GetByIdAsync(int id);
        Task AddAsync(ProductModel entity);
        Task UpdateAsync(ProductModel entity);
        Task DeleteAsync(int id);
        Task<IEnumerable<ProductModel>> GetByCategoryAsync(int categoryId);
        Task<IEnumerable<ProductModel>> GetAllSecond();
        Task<IEnumerable<ProductModel>> GetByPriceRange(decimal min, decimal max);
        Task<List<ProductModel>> GetLatestProductsAsync();
        Task<List<ProductModel>> GetHomeProductsAsync();
        Task<List<ProductModel>> GetProductsByIdsAsync(IEnumerable<int> ids);
        Task<List<ProductModel>> GetProductsByNameAsync(string namepro, string filterJson);
        Task AddProductImagesAsync(int productId, IEnumerable<ProductImages> images);
        Task DeleteProductImagesAsync(IEnumerable<int> imageIds);
        // Method to search products json with their details
        Task<List<ProductModel>> SearchProductsWithDetailsJsonAsync(string keyword);
        // Method to get unique attribute names and values for products matching a keyword
        Task<IEnumerable<(string AttributeName, string AttributeValue)>> GetUniqueAttributesByKeywordAsync(string keyword);
        Task<List<ProductModel>> GetImageProductRandom(int maxProducts);

        //Task<List<ProductModel>> GetImageProductRandom();


    }
}
