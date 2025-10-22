using project_ecommers.Model;

namespace project_ecommers.Interface.IRepo
{
    public interface IRefreshTokenRepo
    {
        Task AddAsync(RefreshTokenModel token);
        Task<RefreshTokenModel?> GetValidTokenAsync(string token);
        Task<bool> RevokeTokenAsync(string refreshToken);
        Task SaveChangesAsync();
    }
}
