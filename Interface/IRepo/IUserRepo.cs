using project_ecommers.Model;
using StructuresOfClassFunction.Models;

namespace project_ecommers.Interface.IRepo
{
    public interface IUserRepo
    {
        Task<Dictionary<int, string>> GetUsersByIdsAsync(IEnumerable<int> ids);
        Task<userModel?> GetByEmailAsync(string email);
        Task<userModel?> GetByIdAsync(int id);
    }
}
