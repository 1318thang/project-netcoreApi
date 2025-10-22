using project_ecommers.Model;
using StructuresOfClassFunction.Models;
using System.Security.Claims;

namespace project_ecommers.Interface.IService
{
    public interface IJwtService
    {
        string GenerateAccessToken(userModel user);
        string GenerateRefreshToken();
        ClaimsPrincipal? GetPrincipalFromExpiredToken(string token);
    }
}
