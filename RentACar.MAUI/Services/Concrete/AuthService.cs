using RentACar.MAUI.Extensions;
using RentACar.MAUI.Models;
using RentACar.MAUI.Services.Abstract;
using System.Net.Http.Json;

namespace RentACar.MAUI.Services.Concrete
{
    public class AuthService : IAuthService
    {
        private readonly HttpClient _httpClient;

        public AuthService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<ApiResponse> ChangePasswordAsync(UserChangePasswordDto userChangePasswordDto)
        {
            using var response = await _httpClient.PutAsJsonAsync("api/auths/change-password", userChangePasswordDto);
            if (!response.IsSuccessStatusCode)
            {
                var errorMessage = await response.ExtractErrorMessageAsync();
                return new ApiResponse { Success = false, Message = errorMessage };
            }
            var responseJson = await response.Content.ReadFromJsonAsync<ApiResponse>();
            if (responseJson == null)
            {
                return new ApiResponse { Success = false, Message = "Sunucudan beklenen yanıt alınamadı." };
            }
            return responseJson;
        }

        public async Task<ApiResponse<TokenResponseDto>> LoginAsync(LoginRequestDto loginRequestDto)
        {
            using var response = await _httpClient.PostAsJsonAsync("api/auths/login", loginRequestDto);
            if (!response.IsSuccessStatusCode)
            {
                var errorMessage = await response.ExtractErrorMessageAsync();
                return new ApiResponse<TokenResponseDto> { Success = false, Message = errorMessage };
            }
            var tokenData = await response.Content.ReadFromJsonAsync<TokenResponseDto>();
            if (tokenData == null)
            {
                return new ApiResponse<TokenResponseDto> { Success = false, Message = "Sunucudan geçersiz yanıt alındı." };
            }
            return new ApiResponse<TokenResponseDto> { Success = true, Data = tokenData };
        }

        public async Task<ApiResponse> LogoutAsync(RefreshTokenRequestDto refreshTokenRequestDto)
        {
            using var response = await _httpClient.PostAsJsonAsync("api/auths/logout", refreshTokenRequestDto);
            if (!response.IsSuccessStatusCode)
            {
                var errorMessage = await response.ExtractErrorMessageAsync();
                return new ApiResponse { Success = false, Message = errorMessage };
            }
            var responseJson = await response.Content.ReadFromJsonAsync<ApiResponse>();
            if (responseJson == null)
            {
                return new ApiResponse { Success = false, Message = "Sunucudan geçersiz yanıt alındı." };
            }
            return responseJson;
        }

        public async Task<ApiResponse<TokenResponseDto>> RegisterAsync(RegisterRequestDto registerRequestDto)
        {
            using var response = await _httpClient.PostAsJsonAsync("api/auths/register", registerRequestDto);
            if (!response.IsSuccessStatusCode)
            {
                var errorMessage = await response.ExtractErrorMessageAsync();
                return new ApiResponse<TokenResponseDto> { Success = false, Message = errorMessage };
            }
            var tokenData = await response.Content.ReadFromJsonAsync<TokenResponseDto>();
            if (tokenData == null)
            {
                return new ApiResponse<TokenResponseDto> { Success = false, Message = "Sunucudan geçersiz yanıt alındı." };
            }
            return new ApiResponse<TokenResponseDto> { Success = true, Data = tokenData };
        }
    }
}