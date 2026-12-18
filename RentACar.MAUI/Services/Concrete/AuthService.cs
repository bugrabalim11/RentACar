using RentACar.MAUI.Extensions;
using RentACar.MAUI.Models;
using RentACar.MAUI.Services.Abstract;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace RentACar.MAUI.Services.Concrete
{
    public class AuthService : IAuthService
    {
        private readonly HttpClient _httpClient;

        public AuthService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<TokenResponseDto?> LoginAsync(LoginRequestDto loginRequestDto)
        {
            var jsonData = JsonSerializer.Serialize(loginRequestDto);
            var content = new StringContent(jsonData, Encoding.UTF8, "application/json");

            using var response = await _httpClient.PostAsync("api/auths/login", content);
            if (response.IsSuccessStatusCode)
            {
                var jsonResponse = await response.Content.ReadAsStringAsync();
                var tokenData = JsonSerializer.Deserialize<TokenResponseDto>(jsonResponse, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                return tokenData;
            }

            return null;
        }

        public async Task<ApiResponse<TokenResponseDto>> RegisterAsync(RegisterRequestDto registerRequestDto)
        {
            using var response = await _httpClient.PostAsJsonAsync("api/auths/register", registerRequestDto);
            if (response.IsSuccessStatusCode)
            {
                var tokenData = await response.Content.ReadFromJsonAsync<TokenResponseDto>();
                if (tokenData != null)
                {
                    return new ApiResponse<TokenResponseDto> { Success = true, Data = tokenData };
                }
                return new ApiResponse<TokenResponseDto> { Success = false, Message = "Sunucudan geçersiz yanıt alındı." };
            }
            var errorMessage = await response.ExtractErrorMessageAsync();
            return new ApiResponse<TokenResponseDto> { Success = false, Message = errorMessage };
        }
    }
}