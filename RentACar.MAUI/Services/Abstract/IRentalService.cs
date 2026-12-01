using RentACar.MAUI.Models;

namespace RentACar.MAUI.Services.Abstract
{
    public interface IRentalService
    {
        Task<ApiResponse<int>> CreateRentalAsync(RentalCreateDto rentalCreateDto);
    }
}
