using Microsoft.EntityFrameworkCore;
using project_ecommers.Data;
using project_ecommers.Interface.IRepo;
using project_ecommers.Model;

namespace project_ecommers.Repository
{
    public class RefreshTokenRepo : IRefreshTokenRepo
    {
        private readonly AppDbContext _context;

        public RefreshTokenRepo(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(RefreshTokenModel token)
        {
            try
            {
                await _context.RefreshTokens.AddAsync(token);
            }
            catch (Exception e)
            {
                throw new NotImplementedException();
            }
        }

        public async Task<RefreshTokenModel?> GetValidTokenAsync(string token)
        {
            try
            {
                return await _context.RefreshTokens
                        .Include(rt => rt.User)
                        .FirstOrDefaultAsync(rt => rt.Token == token && rt.ExpiresAt > DateTime.UtcNow);
            }
            catch (Exception e)
            {
                throw new NotImplementedException();
            }
        }

        public async Task<bool> RevokeTokenAsync(string refreshToken)
        {
            try
            {

                var token = await _context.RefreshTokens
                            .FirstOrDefaultAsync(rt => rt.Token == refreshToken);
                if (token == null)
                {
                    return false; // Không tìm thấy token để thu hồi
                }
                _context.RefreshTokens.Remove(token);
                await _context.SaveChangesAsync();
                return true; // ✅ Thành công
            }
            catch (Exception e)
            {
                Console.WriteLine($"Error revoking token: {e.Message}");
                return false; // ✅ Không ném lỗi nữa, chỉ báo thất bại
            }
    
        }

        public async Task SaveChangesAsync()
        {
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (Exception e)
            {
                throw new NotImplementedException();
            }
        }
    }
}
