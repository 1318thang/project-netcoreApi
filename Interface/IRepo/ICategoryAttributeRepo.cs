using project_ecommers.Model;

namespace project_ecommers.Interface.IRepo
{
    public interface ICategoryAttributeRepo
    {
        Task<List<CategoryAttributeModel>> GetCategoryName();
        Task<List<AttributeModel>> GetAttributesByCategoryAsync(string categoryName);
      
    }
}
