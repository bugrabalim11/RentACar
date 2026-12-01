using RentACar.MAUI.Models;

namespace RentACar.MAUI.Services.Abstract
{
    public interface IOfficeService
    {
        Task<ApiResponse<List<OfficeResultDto>>> GetAllOfficesAsync();
    }
}
