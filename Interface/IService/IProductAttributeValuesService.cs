using project_ecommers.DTO;
using project_ecommers.Model;

namespace project_ecommers.Interface.IService
{
    public interface IProductAttributeValuesService
    {
        Task<ColorProductView> ListColorProduct();
    }
}
