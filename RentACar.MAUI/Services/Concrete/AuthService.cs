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
            var errorMessage = await ReadErrorMessageAsync(response, "Kayıt işlemi başarısız oldu.");
            return new ApiResponse<TokenResponseDto> { Success = false, Message = errorMessage };
        }

        private async Task<string> ReadErrorMessageAsync(HttpResponseMessage response, string fallbackMessage)
        {
            try
            {
                var errorDetails = await response.Content.ReadFromJsonAsync<ErrorDetails>();
                if (errorDetails?.ValidationErrors != null && errorDetails.ValidationErrors.Any())
                {
                    return string.Join(Environment.NewLine, errorDetails.ValidationErrors);
                }
                if (!string.IsNullOrWhiteSpace(errorDetails?.Message))
                {
                    return errorDetails.Message;
                }
            }
            catch (Exception ex) when (ex is JsonException or NotSupportedException)
            {
                return fallbackMessage;
            }
            return fallbackMessage;
        }
    }
}