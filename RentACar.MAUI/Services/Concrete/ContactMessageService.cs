using RentACar.MAUI.Extensions;
using RentACar.MAUI.Models;
using RentACar.MAUI.Services.Abstract;
using System.Net.Http.Json;

namespace RentACar.MAUI.Services.Concrete
{
    public class ContactMessageService : IContactMessageService
    {
        private readonly HttpClient _httpClient;

        public ContactMessageService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<ApiResponse<int>> SendMessageAsync(ContactMessageCreateDto contactMessageCreateDto)
        {
            using var response = await _httpClient.PostAsJsonAsync("api/contact-messages", contactMessageCreateDto);
            if (!response.IsSuccessStatusCode)
            {
                var errorMessage = await response.ExtractErrorMessageAsync();
                return new ApiResponse<int> { Success = false, Message = errorMessage };
            }
            var responseJson = await response.Content.ReadFromJsonAsync<ApiResponse<int>>();
            if (responseJson == null)
            {
                return new ApiResponse<int> { Success = false, Message = "İletişim mesajınız gönderilemedi." };
            }
            return responseJson;
        }
    }
}
