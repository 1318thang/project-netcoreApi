using project_ecommers.DTO;
using project_ecommers.Model;

namespace project_ecommers.Interface.IService
{
    public interface ICategoryAttributeService
    {
        Task<List<CategoryAttributeModel>> GetCategoryName();
        Task<List<AttributeView>> GetAttributesByCategoryAsync(string categoryName);
    }
}
