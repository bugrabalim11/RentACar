using RentACar.MAUI.Models;

namespace RentACar.MAUI.Services.Abstract
{
    public interface ICustomerService
    {
        Task<ApiResponse<CustomerDetailDto>> GetMyCustomerProfileAsync();
        Task<ApiResponse<int>> AddAsync(CustomerCreateDto customerAddDto);
        Task<ApiResponse> UpdateMyProfileAsync(CustomerUpdateMyProfileDto customerUpdateMyProfileDto);
    }
}
