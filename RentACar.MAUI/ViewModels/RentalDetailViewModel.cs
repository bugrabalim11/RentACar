using RentACar.MAUI.Models;
using RentACar.MAUI.Services.Abstract;

namespace RentACar.MAUI.ViewModels
{
    [QueryProperty(nameof(RentalId), "RentalId")]
    public class RentalDetailViewModel : BaseViewModel
    {
        private readonly IRentalService _rentalService;
        private readonly IDialogService _dialogService;

        public RentalDetailViewModel(IRentalService rentalService, IDialogService dialogService)
        {
            _rentalService = rentalService;
            _dialogService = dialogService;
        }

        public int RentalId { get; set { field = value; _ = LoadRentalDetailAsync(); } }
        public RentalDetailDto? RentalDetail { get; set { field = value; OnPropertyChanged(); } }

        public async Task LoadRentalDetailAsync()
        {
            if (IsBusy) return;
            try
            {
                IsBusy = true;
                var rentalDetail = await _rentalService.GetMyRentalByIdAsync(RentalId);
                if (!rentalDetail.Success || rentalDetail.Data == null)
                {
                    await _dialogService.ShowAlertAsync("Hata", rentalDetail.Message ?? "Kiralama detayı getirilemedi.");
                    return;
                }
                RentalDetail = rentalDetail.Data;
            }
            catch (Exception ex)
            {
                await _dialogService.ShowAlertAsync("Hata", $"Kiralama detayları yüklenirken hata oluştu: {ex.Message}");
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}
