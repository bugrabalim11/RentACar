using RentACar.MAUI.Models;

namespace RentACar.MAUI.Services.Abstract
{
    public interface IContactMessageService
    {
        Task<ApiResponse<int>> SendMessageAsync(ContactMessageCreateDto contactMessageCreateDto);
    }
}
