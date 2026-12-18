using RentACar.MAUI.Extensions;
using RentACar.MAUI.Models;
using RentACar.MAUI.Services.Abstract;
using System.Net.Http.Json;

namespace RentACar.MAUI.Services.Concrete
{
    public class OfficeService : IOfficeService
    {
        private readonly HttpClient _httpClient;

        public OfficeService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<ApiResponse<List<OfficeResultDto>>> GetAllOfficesAsync()
        {
            using var response = await _httpClient.GetAsync("api/offices");
            if (!response.IsSuccessStatusCode)
            {
                var errorMessage = await response.ExtractErrorMessageAsync();
                return new ApiResponse<List<OfficeResultDto>> { Success = false, Message = string.IsNullOrWhiteSpace(errorMessage) ? "Sunucu beklenmeyen bir hata döndü." : errorMessage };
            }
            var responseJson = await response.Content.ReadFromJsonAsync<ApiResponse<List<OfficeResultDto>>>();
            if (responseJson == null)
            {
                return new ApiResponse<List<OfficeResultDto>> { Success = false, Message = "Sunucudan veri çekilemedi." };
            }
            return responseJson;
        }
    }
}
