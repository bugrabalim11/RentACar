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
            var response = await _httpClient.GetAsync("api/users/profile");
            if (!response.IsSuccessStatusCode)
            {
                var errorMessage = await ExtractErrorMessageAsync(response);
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
            var response = await _httpClient.PutAsJsonAsync("api/users/profile", userProfileUpdateDto);
            if (!response.IsSuccessStatusCode)
            {
                var errorMessage = await ExtractErrorMessageAsync(response);
                return new ApiResponse { Success = false, Message = errorMessage };
            }
            var responseJson = await response.Content.ReadFromJsonAsync<ApiResponse>();
            if (responseJson == null)
            {
                return new ApiResponse { Success = false, Message = "Sunucudan veri çekilemedi." };
            }
            return responseJson;
        }

        private async Task<string> ExtractErrorMessageAsync(HttpResponseMessage response)
        {
            try
            {
                var error = await response.Content.ReadFromJsonAsync<ApiResponse>();
                if (!string.IsNullOrWhiteSpace(error?.Message))
                {
                    return error.Message;
                }
            }
            catch
            {
            }
            return "Sunucu beklenmeyen bir hata döndü.";
        }
    }
}
