using RentACar.Business.Abstract;
using RentACar.Core.Utilities.Results;
using RentACar.DataAccess.Abstract;

namespace RentACar.Business.Rules
{
    public class UserBusinessRules
    {
        private readonly IUserRepository _userRepository;
        private readonly IRentalReferenceService _rentalReferenceService;
        public UserBusinessRules(IUserRepository userRepository, IRentalReferenceService rentalReferenceService)
        {
            _userRepository = userRepository;
            _rentalReferenceService = rentalReferenceService;
        }

        public async Task<IResult> CheckIfUserHasActiveRentalAsync(int userId)
        {
            return await _rentalReferenceService.CheckIfUserHasActiveRentalAsync(userId);
        }

        public async Task<IResult> CheckIfEmailExistsForUpdateAsync(string email, int currentUserId)
        {
            bool isExist = await _userRepository.AnyAsync(x => x.Email == email && x.Id != currentUserId, ignoreQueryFilters: true);
            if (isExist)
            {
                return new ErrorResult("Bu e-posta adresi zaten kayıtlı! Lütfen başka deneyiniz.");
            }
            return new SuccessResult();
        }

        public async Task<IResult> CheckIfEmailExistsAsync(string email)
        {
            bool existingEmail = await _userRepository.AnyAsync(x => x.Email == email, ignoreQueryFilters: true);
            if (existingEmail)
            {
                return new ErrorResult("Bu e-posta adresi zaten kayıtlı! Lütfen başka deneyiniz.");
            }
            return new SuccessResult();
        }

        public async Task<IResult> CheckIfUserExistsAsync(int userId)
        {
            bool existingUser = await _userRepository.AnyAsync(x => x.Id == userId);
            if (existingUser)
            {
                return new SuccessResult();
            }
            return new ErrorResult("Bu kullanıcı sistemde bulunamadı!");
        }
    }
}