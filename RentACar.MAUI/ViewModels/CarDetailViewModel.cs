using RentACar.MAUI.Extensions;
using RentACar.MAUI.Models;
using RentACar.MAUI.Services.Abstract;
using RentACar.MAUI.Views;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows.Input;

namespace RentACar.MAUI.ViewModels
{
    [QueryProperty(nameof(CarId), "CarId")]
    public class CarDetailViewModel : BaseViewModel
    {
        private readonly ICarService _carService;
        private readonly IDialogService _dialogService;
        private readonly ITokenService _tokenService;
        private readonly ICustomerService _customerService;
        private readonly INavigationService _navigationService;

        public CarDetailViewModel(ICarService carService, IDialogService dialogService, ITokenService tokenService, ICustomerService customerService, INavigationService navigationService)
        {
            _carService = carService;
            _dialogService = dialogService;
            _tokenService = tokenService;
            _customerService = customerService;
            _navigationService = navigationService;
            GoToRentalCommand = new Command(async () => await GoToRentalAsync());
        }
        public ICommand GoToRentalCommand { get; }

        public int CarId { get; set { field = value; _ = LoadCarDetailsAsync(value); } }
        public CarDetailDto? CarDetail { get; set { field = value; OnPropertyChanged(); } }
        public ObservableCollection<string> CarImages { get; } = new();

        public async Task LoadCarDetailsAsync(int carId)
        {
            if (IsBusy) return;
            try
            {
                IsBusy = true;
                var carDetails = await _carService.GetCarDetailAsync(carId);
                if (!carDetails.Success || carDetails.Data == null)
                {
                    await _dialogService.ShowAlertAsync("Hata", carDetails.Message ?? "Araç detayı getirilemedi.");
                    return;
                }
                CarDetail = carDetails.Data;
                CarImages.Clear();
                if (carDetails.Data.CoverImagesUrl != null)
                {
                    foreach (var url in carDetails.Data.CoverImagesUrl)
                    {
                        if (!string.IsNullOrWhiteSpace(url))
                        {
                            var fixedUrl = url.Replace("https://localhost:7085", "http://10.0.2.2:5210");
                            CarImages.Add(fixedUrl);
                        }
                    }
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

        private async Task GoToRentalAsync()
        {
            if (CarDetail == null) return;
            if (!await _tokenService.IsAuthenticatedAsync())
            {
                await _dialogService.ShowAlertAsync("Giriş Gerekli", "Araç kiralayabilmek için giriş yapmalısınız.");
                await _navigationService.NavigateToAsync(nameof(LoginView));
                return;
            }
            if (IsBusy) return;
            try
            {
                IsBusy = true;
                var customerResponse = await _customerService.GetMyCustomerProfileAsync();
                if (!customerResponse.Success || customerResponse.Data == null)
                {
                    bool isConfirmed = await _dialogService.ShowConfirmationAsync("Sürücü Bilgileri Eksik", "Araç kiralayabilmek için önce sürücü bilgilerinizi tamamlamanız gerekiyor. Şimdi tamamlamak ister misiniz?");
                    if (isConfirmed)
                    {
                        await _navigationService.NavigateToAsync(nameof(PersonalInfoView));
                    }
                    return;
                }
            }
            catch (Exception ex)
            {
                await _dialogService.ShowAlertAsync("Hata", ex.ToUserFriendlyMessage());
                return;
            }
            finally
            {
                IsBusy = false;
            }
            var priceString = CarDetail.DailyPrice.ToString(CultureInfo.InvariantCulture);
            await _navigationService.NavigateToAsync($"{nameof(RentalView)}?CarId={CarDetail.Id}&DailyPrice={priceString}");
        }
    }
}
