using RentACar.MAUI.Extensions;
using RentACar.MAUI.Models;
using RentACar.MAUI.Services.Abstract;
using System.Net.Http.Json;

namespace RentACar.MAUI.Services.Concrete
{
    public class ContactInfoService : IContactInfoService
    {
        private readonly HttpClient _httpClient;

        public ContactInfoService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<ApiResponse<List<ContactInfoResultDto>>> GetAllContactInfosAsync()
        {
            using var response = await _httpClient.GetAsync("api/contact-infos");
            if (!response.IsSuccessStatusCode)
            {
                var errorMessage = await response.ExtractErrorMessageAsync();
                return new ApiResponse<List<ContactInfoResultDto>> { Success = false, Message = errorMessage };
            }
            var responseJson = await response.Content.ReadFromJsonAsync<ApiResponse<List<ContactInfoResultDto>>>();
            if (responseJson == null)
            {
                return new ApiResponse<List<ContactInfoResultDto>> { Success = false, Message = "Sunucudan veri çekilemedi." };
            }
            return responseJson;
        }
    }
}
