using RentACar.Core.Utilities.Results;

namespace RentACar.Business.Abstract
{
    public interface IRentalReferenceService
    {
        Task<IResult> CheckIfUserHasActiveRentalAsync(int userId);
    }
}
