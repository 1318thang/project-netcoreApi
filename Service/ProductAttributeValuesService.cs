using project_ecommers.DTO;
using project_ecommers.Interface.IRepo;
using project_ecommers.Interface.IService;
using project_ecommers.Model;

namespace project_ecommers.Service
{
    public class ProductAttributeValuesService : IProductAttributeValuesService
    {
        private readonly IProductAttributeValuesRepo _productAttributeValuesRepo ;
        public ProductAttributeValuesService(IProductAttributeValuesRepo productAttributeValuesRepo)
        {
            _productAttributeValuesRepo = productAttributeValuesRepo;
        }
        public async Task<ColorProductView> ListColorProduct()
        {
            try
            {
                var result = await _productAttributeValuesRepo.ListColorProduct();
                var mapping = new ColorProductView
                {
                    Colors = result.Colors,
                };
                return mapping;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }
        }
    }
}
