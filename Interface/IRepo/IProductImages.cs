using project_ecommers.Model;

namespace project_ecommers.Interface.IRepo
{
    public interface IProductImages
    {
        Task<List<ProductImages>> GetImagesByIdsAsync(IEnumerable<int> imageIds);
    }
}
