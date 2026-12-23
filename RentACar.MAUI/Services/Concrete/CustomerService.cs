using RentACar.MAUI.Extensions;
using RentACar.MAUI.Models;
using RentACar.MAUI.Services.Abstract;
using System.Net.Http.Json;

namespace RentACar.MAUI.Services.Concrete
{
    public class CustomerService : ICustomerService
    {
        private readonly HttpClient _httpClient;

        public CustomerService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<ApiResponse<int>> AddAsync(CustomerCreateDto customerAddDto)
        {
            using var response = await _httpClient.PostAsJsonAsync("api/customers/profile", customerAddDto);
            if (!response.IsSuccessStatusCode)
            {
                var errorMessage = await response.ExtractErrorMessageAsync();
                return new ApiResponse<int> { Success = false, Message = errorMessage };
            }
            var responseJson = await response.Content.ReadFromJsonAsync<ApiResponse<int>>();
            if (responseJson == null)
            {
                return new ApiResponse<int> { Success = false, Message = "Sunucudan beklenen yanıt alınamadı." };
            }
            return responseJson;
        }

        public async Task<ApiResponse<CustomerDetailDto>> GetMyCustomerProfileAsync()
        {
            using var response = await _httpClient.GetAsync("api/customers/profile");
            if (!response.IsSuccessStatusCode)
            {
                var errorMessage = await response.ExtractErrorMessageAsync();
                return new ApiResponse<CustomerDetailDto> { Success = false, Message = errorMessage };
            }
            var responseJson = await response.Content.ReadFromJsonAsync<ApiResponse<CustomerDetailDto>>();
            if (responseJson == null)
            {
                return new ApiResponse<CustomerDetailDto> { Success = false, Message = "Sunucudan beklenen yanıt alınamadı." };
            }
            return responseJson;
        }

        public async Task<ApiResponse> UpdateMyProfileAsync(CustomerUpdateMyProfileDto customerUpdateMyProfileDto)
        {
            using var response = await _httpClient.PutAsJsonAsync("api/customers/profile", customerUpdateMyProfileDto);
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
