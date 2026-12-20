using RentACar.Business.Abstract;
using RentACar.Core.Utilities.Results;
using RentACar.DataAccess.Abstract;

namespace RentACar.Business.Concrete
{
    public class RentalReferenceManager : IRentalReferenceService
    {
        private readonly IRentalRepository _rentalRepository;

        public RentalReferenceManager(IRentalRepository rentalRepository)
        {
            _rentalRepository = rentalRepository;
        }

        public async Task<IResult> CheckIfUserHasActiveRentalAsync(int userId)
        {
            bool isExist = await _rentalRepository.AnyAsync(x => x.Customer.UserId == userId && (x.ReturnDate == null || x.ReturnDate >= DateTime.UtcNow));
            if (isExist)
            {
                return new ErrorResult("Aktif bir kiralamanız olduğu için hesabınızı silemezsiniz.");
            }
            return new SuccessResult();
        }
    }
}
