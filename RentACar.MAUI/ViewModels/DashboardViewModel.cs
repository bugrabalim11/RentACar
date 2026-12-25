using RentACar.MAUI.Extensions;
using RentACar.MAUI.Models;
using RentACar.MAUI.Services.Abstract;
using RentACar.MAUI.Views;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace RentACar.MAUI.ViewModels
{
    public class DashboardViewModel : BaseViewModel
    {
        private readonly ICarService _carService;
        private readonly IDialogService _dialogService;
        private readonly INavigationService _navigationService;

        public DashboardViewModel(ICarService carService, IDialogService dialogService, INavigationService navigationService)
        {
            _carService = carService;
            _dialogService = dialogService;
            _navigationService = navigationService;
            SelectCarCommand = new Command<CarResultDto>(async (car) => await GoToCarDetailAsync(car));
        }
        public ICommand SelectCarCommand { get; }
        public ObservableCollection<CarResultDto> Cars { get; } = new();

        public async Task LoadCarsAsync()
        {
            if (IsBusy) return;
            try
            {
                IsBusy = true;
                var result = await _carService.GetAllCarsAsync();
                if (!result.Success || result.Data == null)
                {
                    await _dialogService.ShowAlertAsync("Hata", result.Message ?? "Araçlar yüklenirken bir hata oluştu.");
                    return;
                }

                Cars.Clear();
                foreach (var car in result.Data)
                {
                    Cars.Add(car);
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

        private async Task GoToCarDetailAsync(CarResultDto car)
        {
            if (car == null) return;
            await _navigationService.NavigateToAsync($"{nameof(CarDetailView)}?CarId={car.Id}");
        }
    }
}
