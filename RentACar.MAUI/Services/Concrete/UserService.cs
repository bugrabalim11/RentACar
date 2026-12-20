using RentACar.MAUI.Extensions;
using RentACar.MAUI.Models;
using RentACar.MAUI.Services.Abstract;
using System.Net.Http.Json;

namespace RentACar.MAUI.Services.Concrete
{
    public class UserService : IUserService
    {
        private readonly HttpClient _httpClient;

        public UserService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<ApiResponse<UserResultDto>> GetMyProfileAsync()
        {
            using var response = await _httpClient.GetAsync("api/users/profile");
            if (!response.IsSuccessStatusCode)
            {
                var errorMessage = await response.ExtractErrorMessageAsync();
                return new ApiResponse<UserResultDto> { Success = false, Message = errorMessage };
            }
            var responseJson = await response.Content.ReadFromJsonAsync<ApiResponse<UserResultDto>>();
            if (responseJson == null)
            {
                return new ApiResponse<UserResultDto> { Success = false, Message = "Sunucudan veri çekilemedi." };
            }
            return responseJson;
        }

        public async Task<ApiResponse> UpdateMyProfileAsync(UserProfileUpdateDto userProfileUpdateDto)
        {
            using var response = await _httpClient.PutAsJsonAsync("api/users/profile", userProfileUpdateDto);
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

        public async Task<ApiResponse> DeleteMyAccountAsync()
        {
            using var response = await _httpClient.DeleteAsync("api/users/profile");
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
    }
}
