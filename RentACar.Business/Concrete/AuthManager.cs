using AutoMapper;
using Microsoft.Extensions.Configuration;
using RentACar.Business.Abstract;
using RentACar.Business.Rules;
using RentACar.Core.Aspects.Autofac.Transaction;
using RentACar.Core.Entities.Concrete;
using RentACar.Core.Exceptions;
using RentACar.Core.Utilities.Business;
using RentACar.Core.Utilities.Results;
using RentACar.Core.Utilities.Security.Hashing;
using RentACar.Core.Utilities.Security.Jwt;
using RentACar.DataAccess.Abstract;
using RentACar.Dtos.AuthDtos;
using RentACar.Dtos.UserDtos;
using RentACar.Dtos.UserOperationClaimDtos;

namespace RentACar.Business.Concrete
{
    public class AuthManager : IAuthService
    {
        private readonly IUserAuthService _userAuthService;
        private readonly ITokenHelper _tokenHelper;
        private readonly IMapper _mapper;
        private readonly IAdminUserOperationClaimService _adminUserOperationClaimService;
        private readonly IOperationClaimService _operationClaimService;
        private readonly IRefreshTokenRepository _refreshTokenRepository;
        private readonly TokenOptions _tokenOptions;
        private readonly AuthBusinessRules _authBusinessRules;

        public AuthManager(IUserAuthService userAuthService, ITokenHelper tokenHelper,
            IMapper mapper, IAdminUserOperationClaimService adminUserOperationClaimService,
            IOperationClaimService operationClaimService, AuthBusinessRules authBusinessRules,
            IRefreshTokenRepository refreshTokenRepository, IConfiguration configuration)
        {
            _userAuthService = userAuthService;
            _tokenHelper = tokenHelper;
            _mapper = mapper;
            _adminUserOperationClaimService = adminUserOperationClaimService;
            _operationClaimService = operationClaimService;
            _refreshTokenRepository = refreshTokenRepository;
            _tokenOptions = configuration.GetSection("TokenOptions").Get<TokenOptions>() ?? new TokenOptions();
            _authBusinessRules = authBusinessRules;
        }

        public async Task<IResult> ChangePasswordAsync(int userId, UserChangePasswordDto userChangePasswordDto)
        {
            var user = await _userAuthService.GetByIdForAuthAsync(userId);
            if (!user.Success || user.Data == null)
            {
                throw new BusinessException("Kullanıcı bulunamadı.");
            }

            if (!HashingHelper.VerifyPasswordHash(userChangePasswordDto.OldPassword, user.Data.PasswordHash, user.Data.PasswordSalt))
            {
                throw new BusinessException("Eski şifreniz hatalı!");
            }

            byte[] passwordHash, passwordSalt;
            HashingHelper.CreatePasswordHash(userChangePasswordDto.NewPassword, out passwordHash, out passwordSalt);
            user.Data.PasswordHash = passwordHash;
            user.Data.PasswordSalt = passwordSalt;

            var result = await _userAuthService.UpdateForAuthAsync(user.Data);
            return new SuccessResult(result.Message ?? "Şifre başarıyla değiştirildi.");
        }

        public async Task<IResult> LogoutAsync(string refreshToken)
        {
            // TODO: [V2 - Mobil API Entegrasyonu] Gelen refreshToken veritabanından bulunup silinecek (Invalidate işlemi).
            throw new NotImplementedException("Refresh token mimarisi V2'de eklenecek.");
        }

        public async Task<IDataResult<AccessToken>> CreateAccessTokenAsync(User user)
        {
            var claimsResult = await _userAuthService.GetClaimsAsync(user);
            var accessToken = _tokenHelper.CreateToken(user, claimsResult.Data);

            var rawRefreshToken = _tokenHelper.CreateRefreshToken();
            var tokenHash = HashingHelper.CreateSha256Hash(rawRefreshToken);

            var refreshTokenEntity = new RefreshToken
            {
                UserId = user.Id,
                TokenHash = tokenHash,
                ExpirationDate = DateTime.UtcNow.AddDays(_tokenOptions.RefreshTokenExpiration)
            };

            await _refreshTokenRepository.AddAsync(refreshTokenEntity);

            accessToken.RefreshToken = rawRefreshToken;
            accessToken.RefreshTokenExpiration = refreshTokenEntity.ExpirationDate;

            return new SuccessDataResult<AccessToken>(accessToken, "Erişim bileti (Token) başarıyla oluşturuldu.");
        }

        public async Task<IDataResult<AccessToken>> LoginAsync(UserForLoginDto userForLoginDto)
        {
            userForLoginDto.Email = userForLoginDto.Email.Trim().ToLower();
            var userToCheck = await _userAuthService.GetByMailAsync(userForLoginDto.Email);
            if (!userToCheck.Success || userToCheck.Data == null)
            {
                throw new BusinessException("E-posta veya şifre hatalı!");
            }

            IResult? result = BusinessRules.Run(
                _authBusinessRules.CheckIfUserActive(userToCheck.Data.IsDeleted)
            );
            if (result != null)
            {
                throw new BusinessException(result.Message ?? "Kullanıcı pasif durumda.");
            }

            if (!HashingHelper.VerifyPasswordHash(userForLoginDto.Password, userToCheck.Data.PasswordHash, userToCheck.Data.PasswordSalt))
            {
                throw new BusinessException("E-posta veya şifre hatalı!");
            }

            var accessTokenResult = await CreateAccessTokenAsync(userToCheck.Data);

            return new SuccessDataResult<AccessToken>(accessTokenResult.Data, "Sisteme başarıyla giriş yapıldı.");
        }

        [TransactionScopeAspect]
        public async Task<IDataResult<AccessToken>> RegisterAsync(UserForRegisterDto userForRegisterDto)
        {
            userForRegisterDto.Email = userForRegisterDto.Email.Trim().ToLower();
            IResult? result = BusinessRules.Run(
                await _authBusinessRules.CheckIfEmailExistsAsync(userForRegisterDto.Email)
            );
            if (result != null)
            {
                throw new BusinessException(result.Message ?? "Bu kullanıcı kayıtlı! Lütfen başka deneyiniz.");
            }

            byte[] passwordHash, passwordSalt;
            HashingHelper.CreatePasswordHash(userForRegisterDto.Password, out passwordHash, out passwordSalt);

            var user = _mapper.Map<User>(userForRegisterDto);

            user.PasswordHash = passwordHash;
            user.PasswordSalt = passwordSalt;
            user.IsDeleted = false;

            await _userAuthService.AddAsync(user);

            var defaultRole = await _operationClaimService.GetIdByNameAsync("user");
            UserOperationClaimCreateDto userOperationClaimCreateDto = new UserOperationClaimCreateDto
            {
                UserId = user.Id,
                OperationClaimId = defaultRole.Data
            };
            await _adminUserOperationClaimService.AddAsync(userOperationClaimCreateDto);

            var accessTokenResult = await CreateAccessTokenAsync(user);

            return new SuccessDataResult<AccessToken>(accessTokenResult.Data, "Kayıt işlemi başarıyla tamamlandı.");
        }
    }
}
