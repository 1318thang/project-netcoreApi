using Microsoft.AspNetCore.Identity.Data;
using project_ecommers.DTO.Auth;
using System.Threading.Tasks;

namespace project_ecommers.Interface.IService
{
    public interface IAuthService
    {
        Task<LoginReponse> LoginAsync(string email, string password);
        Task<string> RefreshAsync(string token);
        Task<ServiceResponse> LogoutAsync (string refreshToken);
    }
}
