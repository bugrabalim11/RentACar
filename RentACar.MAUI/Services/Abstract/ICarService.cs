using RentACar.MAUI.Models;

namespace RentACar.MAUI.Services.Abstract
{
    public interface ICarService
    {
        Task<ApiResponse<List<CarResultDto>>> GetAllCarsAsync();
        Task<ApiResponse<CarDetailDto>> GetCarDetailAsync(int carId);
    }
}
