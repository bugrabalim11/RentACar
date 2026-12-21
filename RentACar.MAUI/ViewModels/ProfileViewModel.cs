using RentACar.MAUI.Services.Abstract;
using RentACar.MAUI.Views;
using System.Windows.Input;

namespace RentACar.MAUI.ViewModels
{
    public class ProfileViewModel : BaseViewModel
    {
        private readonly ITokenService _tokenService;
        private readonly IDialogService _dialogService;

        public ProfileViewModel(ITokenService tokenService, IDialogService dialogService)
        {
            _tokenService = tokenService;
            _dialogService = dialogService;
            GoToLoginCommand = new Command(async () => await Shell.Current.GoToAsync(nameof(LoginView)));
            GoToLogoutCommand = new Command(async () => await LogoutAsync());
            GoToRegisterCommand = new Command(async () => await Shell.Current.GoToAsync(nameof(RegisterView)));
            GoToMyRentalsCommand = new Command(async () => await Shell.Current.GoToAsync(nameof(MyRentalView)));
            GoToPersonalInfoCommand = new Command(async () => await Shell.Current.GoToAsync(nameof(PersonalInfoView)));
            GoToChangePasswordCommand = new Command(async () => await Shell.Current.GoToAsync(nameof(ChangePasswordView)));
        }

        public ICommand GoToLoginCommand { get; }
        public ICommand GoToLogoutCommand { get; }
        public ICommand GoToRegisterCommand { get; }
        public ICommand GoToMyRentalsCommand { get; }
        public ICommand GoToPersonalInfoCommand { get; }
        public ICommand GoToChangePasswordCommand { get; }

        public bool IsLoggedIn { get; set { field = value; OnPropertyChanged(); OnPropertyChanged(nameof(IsGuest)); } }
        public bool IsGuest => !IsLoggedIn;

        public async Task LoadProfileAsync()
        {
            if (IsBusy) return;
            IsLoggedIn = await _tokenService.IsAuthenticatedAsync();
        }

        private async Task LogoutAsync()
        {
            _tokenService.ClearToken();
            IsLoggedIn = false;
            await _dialogService.ShowAlertAsync("Bilgi", "Başarıyla çıkış yapıldı.");
        }
    }
}
