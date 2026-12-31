using RentACar.MAUI.Models;

namespace RentACar.MAUI.Services.Abstract
{
    public interface IAuthService
    {
        Task<ApiResponse<TokenResponseDto>> LoginAsync(LoginRequestDto loginRequestDto);
        Task<ApiResponse<TokenResponseDto>> RegisterAsync(RegisterRequestDto registerRequestDto);
        Task<ApiResponse> ChangePasswordAsync(UserChangePasswordDto changePasswordDto);
        Task<ApiResponse> LogoutAsync(RefreshTokenRequestDto refreshTokenRequestDto);
    }
}
