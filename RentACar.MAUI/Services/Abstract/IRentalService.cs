using RentACar.MAUI.Models;

namespace RentACar.MAUI.Services.Abstract
{
    public interface IRentalService
    {
        Task<ApiResponse<int>> CreateRentalAsync(RentalCreateDto rentalCreateDto);
        Task<ApiResponse<List<RentalResultDto>>> GetMyRentalsAsync();
        Task<ApiResponse<RentalDetailDto>> GetMyRentalByIdAsync(int id);
    }
}
