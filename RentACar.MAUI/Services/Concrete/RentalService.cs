using RentACar.MAUI.Models;
using RentACar.MAUI.Services.Abstract;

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
            throw new NotImplementedException();
        }
    }
}
