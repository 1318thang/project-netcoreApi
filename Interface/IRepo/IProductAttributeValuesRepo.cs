using project_ecommers.Model;

namespace project_ecommers.Interface.IRepo
{
    public interface IProductAttributeValuesRepo
    {
        Task AddProAttributeAsync(int proId , List<ProductAttributeValuesModel> attributes);
        Task UpdateProAttributeAsync(int proId, List<ProductAttributeValuesModel> attributes);
        Task<ColorProduct> ListColorProduct();
    }
}
