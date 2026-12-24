using RentACar.MAUI.Models;

namespace RentACar.MAUI.Services.Abstract
{
    public interface IContactInfoService
    {
        Task<ApiResponse<List<ContactInfoResultDto>>> GetAllContactInfosAsync();
    }
}
