using RentACar.MAUI.Models;

namespace RentACar.MAUI.Services.Abstract
{
    public interface IUserService
    {
        Task<ApiResponse<UserResultDto>> GetMyProfileAsync();
        Task<ApiResponse> UpdateMyProfileAsync(UserProfileUpdateDto userProfileUpdateDto);
        Task<ApiResponse> DeleteMyAccountAsync();
    }
}
