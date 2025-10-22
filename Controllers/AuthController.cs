using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using project_ecommers.DTO.Auth;
using project_ecommers.Interface.IService;
using LoginRequest = project_ecommers.DTO.Auth.LoginRequest;

namespace project_ecommers.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }
        // ✅ Đăng nhập — tạo AccessToken + RefreshToken
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            if (request == null || string.IsNullOrEmpty(request.Email) || string.IsNullOrEmpty(request.Password))
                return BadRequest("Email and password are required.");

            try
            {
                var loginResponse = await _authService.LoginAsync(request.Email, request.Password);

                return Ok(loginResponse);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", detail = ex.Message });
            }
        }

        // ✅ Refresh token — cấp lại AccessToken mới khi hết hạn
        [HttpPost("refresh-token")]
        public async Task<IActionResult> Refresh([FromBody] RefreshTokenRequest request)
        {
            if (string.IsNullOrEmpty(request.RefreshToken))
                return BadRequest("Refresh token is required.");

            try
            {
                var newAccessToken = await _authService.RefreshAsync(request.RefreshToken);
                return Ok(new { accessToken = newAccessToken });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", detail = ex.Message });
            }
        }
        [HttpPost("logout")]
        public async Task<IActionResult> Logout([FromBody] string refreshToken)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(refreshToken))
                    return BadRequest(new { message = "Refresh token không hợp lệ." });

                var response = await _authService.LogoutAsync(refreshToken);

                if (!response.Success)
                    return BadRequest(new { message = response.Message });
                return Ok(new { message = "Logged out successfully" });

            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", detail = ex.Message });
            }
            // Xử lý đăng xuất (nếu cần)
        }
    }
}
