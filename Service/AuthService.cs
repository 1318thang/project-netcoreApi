using Microsoft.AspNetCore.Identity.Data;
using Microsoft.EntityFrameworkCore;
using project_ecommers.DTO.Auth;
using project_ecommers.Interface.IRepo;
using project_ecommers.Interface.IService;
using project_ecommers.Jwt;
using project_ecommers.Model;
using StructuresOfClassFunction.Interface.Repository;

namespace project_ecommers.Service
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepo _userRepository;
        private readonly IRefreshTokenRepo _refreshTokenRepository;
        private readonly IJwtService _jwtService;

        public AuthService(
            IUserRepo userRepository,
            IRefreshTokenRepo refreshTokenRepository,
            IJwtService jwtService)
        {
            _userRepository = userRepository;
            _refreshTokenRepository = refreshTokenRepository;
            _jwtService = jwtService;
        }

        public async Task<LoginReponse> LoginAsync(string email, string password)
        {
            var user = await _userRepository.GetByEmailAsync(email);
            if (user == null || !BCrypt.Net.BCrypt.Verify(password, user.passwordHash))
                throw new UnauthorizedAccessException("Invalid credentials");

            var accessToken = _jwtService.GenerateAccessToken(user);
            var refreshTokenString  = _jwtService.GenerateRefreshToken();

            // 2️⃣ Tạo đối tượng RefreshTokenModel để lưu DB
            var refreshToken = new RefreshTokenModel
            {
                UserId = user.Id,
                Token = refreshTokenString,
                ExpiresAt = DateTime.UtcNow.AddDays(7),
                CreatedAt = DateTime.UtcNow,
                
            };

            refreshToken.UserId = user.Id;

            await _refreshTokenRepository.AddAsync(refreshToken);
            await _refreshTokenRepository.SaveChangesAsync();

            return new LoginReponse
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken.Token,
                Role = user.role, // ✅ thêm role từ database
                id = user.Id
            };
        }

        public async Task<ServiceResponse> LogoutAsync(string refreshToken)
        {
            try
            {
                var result = await _refreshTokenRepository.RevokeTokenAsync(refreshToken);
                if (!result)
                {
                    return new ServiceResponse
                    {
                        Success = false,
                        Message = "Không tìm thấy hoặc không thể thu hồi token."
                    };
                }
                else
                {
                    Console.WriteLine("✅ Đăng xuất thành công, token đã bị thu hồi.");
                    return new ServiceResponse
                    {
                        Success = true,
                        Message = "Đăng xuất thành công, token đã bị thu hồi."
                    };
                }

            }
            catch (Exception ex)
            {
                // Log the exception (you can use a logging framework here)
                Console.WriteLine($"Error during logout: {ex.Message}");
                return new ServiceResponse
                {
                    Success = false,
                    Message = $"Error during logout: {ex.Message}"
                };
            }
        }

        public async Task<string> RefreshAsync(string token)
        {
            var refreshToken = await _refreshTokenRepository.GetValidTokenAsync(token);

            if (refreshToken == null)
                throw new UnauthorizedAccessException("Invalid or expired refresh token");

            return _jwtService.GenerateAccessToken(refreshToken.User);
        }

        
    }
}
