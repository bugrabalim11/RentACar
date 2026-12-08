using RentACar.MAUI.Models;
using RentACar.MAUI.Services.Abstract;
using System.Net.Http.Json;

namespace RentACar.MAUI.Services.Concrete
{
    public class RentalService : IRentalService
    {
        private readonly HttpClient _httpClient;

        public RentalService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<ApiResponse<int>> CreateRentalAsync(RentalCreateDto rentalCreateDto)
        {
            var response = await _httpClient.PostAsJsonAsync("api/rentals", rentalCreateDto);
            if (!response.IsSuccessStatusCode)
            {
                var errorMessage = await ExtractErrorMessageAsync(response);
                return new ApiResponse<int> { Success = false, Message = errorMessage };
            }
            var responseJson = await response.Content.ReadFromJsonAsync<ApiResponse<int>>();
            if (responseJson == null)
            {
                return new ApiResponse<int> { Success = false, Message = "Sunucudan veri çekilemedi." };
            }
            return responseJson;
        }

        public async Task<ApiResponse<RentalDetailDto>> GetMyRentalByIdAsync(int id)
        {
            var response = await _httpClient.GetAsync($"api/rentals/my-rentals/{id}");
            if (!response.IsSuccessStatusCode)
            {
                var errorMessage = await ExtractErrorMessageAsync(response);
                return new ApiResponse<RentalDetailDto> { Success = false, Message = errorMessage };
            }
            var responseJson = await response.Content.ReadFromJsonAsync<ApiResponse<RentalDetailDto>>();
            if (responseJson == null)
            {
                return new ApiResponse<RentalDetailDto> { Success = false, Message = "Sunucudan veri çekilemedi." };
            }
            return responseJson;
        }

        public async Task<ApiResponse<List<RentalResultDto>>> GetMyRentalsAsync()
        {
            var response = await _httpClient.GetAsync("api/rentals/my-rentals");
            if (!response.IsSuccessStatusCode)
            {
                var errorMessage = await ExtractErrorMessageAsync(response);
                return new ApiResponse<List<RentalResultDto>> { Success = false, Message = errorMessage };
            }
            var responseJson = await response.Content.ReadFromJsonAsync<ApiResponse<List<RentalResultDto>>>();
            if (responseJson == null)
            {
                return new ApiResponse<List<RentalResultDto>> { Success = false, Message = "Sunucudan veri çekilemedi." };
            }
            return responseJson;
        }

        private async Task<string> ExtractErrorMessageAsync(HttpResponseMessage response)
        {
            try
            {
                var errorObj = await response.Content.ReadFromJsonAsync<ApiResponse<object>>();
                if (!string.IsNullOrWhiteSpace(errorObj?.Message))
                {
                    return errorObj.Message;
                }
            }
            catch
            {
            }
            return "Sunucu beklenmeyen bir hata döndü.";
        }
    }
}
