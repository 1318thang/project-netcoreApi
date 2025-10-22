using project_ecommers.DTO;
using project_ecommers.Model;
using StructuresOfClassFunction.DTO;
using StructuresOfClassFunction.Interface.Service;
using StructuresOfClassFunction.Models;

namespace project_ecommers.Interface.IService
{
    public interface IProService
    {
        Task<IEnumerable<ProductView>> GetAllAsync();

        Task<ProductView> GetByIdAsync(int id);

        Task<ProductView> CreateAsync(ProductView entity, List<ProductAttributeValuesView> attributes);

        Task UpdateAsync(ProductView entity);

        Task DeleteAsync(int id);
        Task<IEnumerable<ProductView>> Filter<T>(T filter);

        Task<IEnumerable<ProductView>> Search(string keyword);

        Task<IEnumerable<ProductView>> GetByPriceRange(decimal min, decimal max);

        Task<IEnumerable<ProductView>> GetDiscountedProducts();
        Task<List<ProductView>> GetLatestProductsAsync();
        Task<List<ProductView>> GetHomeProductsAsync();
        Task<List<ProductView>> GetProductsByNameAsync(string namepro, string? filterJson);
        Task DeleteProductImagesAsync(IEnumerable<int> imageIds);
        Task AddProductImagesAsync(int productId, IEnumerable<ProductImages> images);
        Task<List<ProductView>> SearchProductsWithDetailsJsonAsync(string keyword);
        Task<IEnumerable<AttributeValueDto>> GetUniqueAttributesByKeywordAsync(string keyword);
        Task<List<ProductModel>> GetImageProductRandom(int maxProducts);
    }
}
