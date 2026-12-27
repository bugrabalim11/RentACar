using RentACar.Core.Entities.Concrete;
using RentACar.Core.Utilities.Results;
using RentACar.Core.Utilities.Security.Jwt;
using RentACar.Dtos.AuthDtos;
using RentACar.Dtos.UserDtos;

namespace RentACar.Business.Abstract
{
    public interface IAuthService
    {
        Task<IDataResult<AccessToken>> RegisterAsync(UserForRegisterDto userForRegisterDto);
        Task<IDataResult<AccessToken>> LoginAsync(UserForLoginDto userForLoginDto);
        Task<IDataResult<AccessToken>> CreateAccessTokenAsync(User user);
        Task<IResult> ChangePasswordAsync(int userId, UserChangePasswordDto userChangePasswordDto);
        Task<IResult> LogoutAsync(string refreshToken);
        Task<IDataResult<AccessToken>> RefreshTokenAsync(string refreshToken);
    }
}
