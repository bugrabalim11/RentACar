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
                var errorMessage = await response.Content.ReadAsStringAsync();
                return new ApiResponse<int> { Success = false, Message = string.IsNullOrWhiteSpace(errorMessage) ? "Sunucu beklenmeyen bir hata döndü." : errorMessage };
            }
            var responseJson = await response.Content.ReadFromJsonAsync<ApiResponse<int>>();
            if(responseJson == null)
            {
                return new ApiResponse<int> { Success = false, Message = "Sunucudan veri çekilemedi." };
            }
            return responseJson;
        }
    }
}
