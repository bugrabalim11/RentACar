using RentACar.MAUI.Extensions;
using RentACar.MAUI.Models;
using RentACar.MAUI.Services.Abstract;
using System.Net.Http.Json;

namespace RentACar.MAUI.Services.Concrete
{
    public class CarService : ICarService
    {
        private readonly HttpClient _httpClient;

        public CarService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<ApiResponse<List<CarResultDto>>> GetAllCarsAsync()
        {
            using var response = await _httpClient.GetAsync("api/cars");
            if (!response.IsSuccessStatusCode)
            {
                var errorMessage = await response.ExtractErrorMessageAsync();
                return new ApiResponse<List<CarResultDto>> { Success = false, Message = errorMessage };
            }
            var responseJson = await response.Content.ReadFromJsonAsync<ApiResponse<List<CarResultDto>>>();
            if (responseJson == null)
            {
                return new ApiResponse<List<CarResultDto>> { Success = false, Message = "Sunucudan veri çekilemedi." };
            }
            return responseJson;
        }

        public async Task<ApiResponse<CarDetailDto>> GetCarDetailAsync(int carId)
        {
            if (carId <= 0)
            {
                return new ApiResponse<CarDetailDto> { Success = false, Message = "Geçersiz araç bilgisi." };
            }

            using var response = await _httpClient.GetAsync($"api/cars/{carId}");
            if (!response.IsSuccessStatusCode)
            {
                var errorMessage = await response.ExtractErrorMessageAsync();
                return new ApiResponse<CarDetailDto> { Success = false, Message = errorMessage };
            }
            var responseJson = await response.Content.ReadFromJsonAsync<ApiResponse<CarDetailDto>>();
            if (responseJson == null)
            {
                return new ApiResponse<CarDetailDto> { Success = false, Message = "Sunucudan veri çekilemedi." };
            }
            return responseJson;
        }
    }
}