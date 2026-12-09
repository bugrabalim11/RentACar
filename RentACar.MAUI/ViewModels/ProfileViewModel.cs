using RentACar.MAUI.Models;
using RentACar.MAUI.Services.Abstract;
using RentACar.MAUI.Views;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace RentACar.MAUI.ViewModels
{
    public class ProfileViewModel : BaseViewModel
    {
        private readonly ITokenService _tokenService;
        private readonly IRentalService _rentalService;
        private readonly IDialogService _dialogService;

        public ProfileViewModel(ITokenService tokenService, IRentalService rentalService, IDialogService dialogService)
        {
            _tokenService = tokenService;
            _rentalService = rentalService;
            _dialogService = dialogService;
            GoToLoginCommand = new Command(async () => await Shell.Current.GoToAsync(nameof(LoginView)));
            GoToLogoutCommand = new Command(async () => await LogoutAsync());
            GoToRentalDetailCommand = new Command<RentalResultDto>(async (rental) => await GoToRentalDetailAsync(rental));
        }

        public ICommand GoToLoginCommand { get; }
        public ICommand GoToLogoutCommand { get; }
        public ICommand GoToRentalDetailCommand { get; }

        public bool IsLoggedIn { get; set { field = value; OnPropertyChanged(); OnPropertyChanged(nameof(IsGuest)); } }
        public bool IsGuest => !IsLoggedIn;
        public ObservableCollection<RentalResultDto> MyRentals { get; set; } = new ObservableCollection<RentalResultDto>();

        public async Task LoadProfileAsync()
        {
            if (IsBusy) return;
            IsLoggedIn = await _tokenService.IsAuthenticatedAsync();
            if (!IsLoggedIn)
            {
                MyRentals.Clear();
                return;
            }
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
                await _dialogService.ShowAlertAsync("Bağlantı Hatası", $"Kiralamalar yüklenirken bir hata oluştu: {ex.Message}");
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task LogoutAsync()
        {
            _tokenService.ClearToken();
            MyRentals.Clear();
            IsLoggedIn = false;
            await _dialogService.ShowAlertAsync("Bilgi", "Başarıyla çıkış yapıldı.");
        }

        private async Task GoToRentalDetailAsync(RentalResultDto? rental)
        {
            if (rental == null) return;
            await Shell.Current.GoToAsync($"{nameof(RentalDetailView)}?RentalId={rental.Id}");
        }
    }
}
