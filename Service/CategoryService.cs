using AutoMapper;
using project_ecommers.DTO;
using project_ecommers.Interface.IRepo;
using project_ecommers.Interface.IService;
using project_ecommers.Model;
using project_ecommers.Repository;

namespace project_ecommers.Service
{
    public class CategoryService : ICategoryAttributeService
    {
        private readonly ICategoryAttributeRepo _categoryRepository;
        private readonly IMapper _mapper;

        public CategoryService(ICategoryAttributeRepo categoryRepository, IMapper mapper)
        {
            _categoryRepository = categoryRepository;
            _mapper = mapper;
        }
        public async Task<List<AttributeView>> GetAttributesByCategoryAsync(string categoryName)
        {
            try
            {
                var attributes = await _categoryRepository.GetAttributesByCategoryAsync(categoryName);

                // mapping view -> model (using mapper)
                var dto = _mapper.Map<List<AttributeView>>(attributes);
                return dto;
            }
            catch (Exception ex)
            {
                // Log the exception (you can use a logging framework here)
                Console.WriteLine($"An error occurred: {ex.Message}");
                throw; // Re-throw the exception after logging it
            }
        }

        public Task<List<CategoryAttributeModel>> GetCategoryName()
        {
            try
            {
                var data= _categoryRepository.GetCategoryName();
                return data;
            }
            catch (Exception ex) {
                // Log the exception (you can use a logging framework here)
                Console.WriteLine($"An error occurred: {ex.Message}");
                throw; // Re-throw the exception after logging it
            }
        }
    }
}
