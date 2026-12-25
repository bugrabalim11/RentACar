using RentACar.MAUI.Extensions;
using RentACar.MAUI.Models;
using RentACar.MAUI.Services.Abstract;
using RentACar.MAUI.Views;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace RentACar.MAUI.ViewModels
{
    public class MyRentalViewModel : BaseViewModel
    {
        private readonly IRentalService _rentalService;
        private readonly IDialogService _dialogService;
        private readonly INavigationService _navigationService;

        public MyRentalViewModel(IRentalService rentalService, IDialogService dialogService, INavigationService navigationService)
        {
            _rentalService = rentalService;
            _dialogService = dialogService;
            _navigationService = navigationService;
            GoToRentalDetailCommand = new Command<RentalResultDto>(async (rental) => await GoToRentalDetailAsync(rental));
        }
        public ICommand GoToRentalDetailCommand { get; }

        public ObservableCollection<RentalResultDto> MyRentals { get; set; } = new ObservableCollection<RentalResultDto>();

        public async Task LoadMyRentalsAsync()
        {
            if (IsBusy) return;
            try
            {
                IsBusy = true;
                var result = await _rentalService.GetMyRentalsAsync();
                if (result.Success && result.Data != null)
                {
                    MyRentals.Clear();
                    foreach (var rental in result.Data)
                    {
                        MyRentals.Add(rental);
                    }
                }
                else
                {
                    await _dialogService.ShowAlertAsync("Hata", result.Message ?? "Kiralamalar yüklenirken bir hata oluştu!");
                }
            }
            catch (Exception ex)
            {
                await _dialogService.ShowAlertAsync("Hata", ex.ToUserFriendlyMessage());
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task GoToRentalDetailAsync(RentalResultDto? rental)
        {
            if (rental == null) return;
            await _navigationService.NavigateToAsync($"{nameof(RentalDetailView)}?RentalId={rental.Id}");
        }
    }
}
