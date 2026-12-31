using RentACar.MAUI.Extensions;
using RentACar.MAUI.Models;
using RentACar.MAUI.Services.Abstract;
using RentACar.MAUI.Views;
using System.Windows.Input;

namespace RentACar.MAUI.ViewModels
{
    public class ProfileViewModel : BaseViewModel
    {
        private readonly ITokenService _tokenService;
        private readonly IDialogService _dialogService;
        private readonly IUserService _userService;
        private readonly INavigationService _navigationService;
        private readonly IAuthService _authService;

        public ProfileViewModel(ITokenService tokenService, IDialogService dialogService, IUserService userService, INavigationService navigationService, IAuthService authService)
        {
            _tokenService = tokenService;
            _dialogService = dialogService;
            _userService = userService;
            _navigationService = navigationService;
            _authService = authService;
            GoToLoginCommand = new Command(async () => await _navigationService.NavigateToAsync(nameof(LoginView)));
            GoToRegisterCommand = new Command(async () => await _navigationService.NavigateToAsync(nameof(RegisterView)));
            GoToMyRentalsCommand = new Command(async () => await _navigationService.NavigateToAsync(nameof(MyRentalView)));
            GoToPersonalInfoCommand = new Command(async () => await _navigationService.NavigateToAsync(nameof(PersonalInfoView)));
            GoToChangePasswordCommand = new Command(async () => await _navigationService.NavigateToAsync(nameof(ChangePasswordView)));
            GoToContactCommand = new Command(async () => await _navigationService.NavigateToAsync(nameof(ContactView)));
            GoToLogoutCommand = new Command(async () => await LogoutAsync());
            DeleteMyAccountCommand = new Command(async () => await DeleteMyAccountAsync());
        }

        public ICommand GoToLoginCommand { get; }
        public ICommand GoToRegisterCommand { get; }
        public ICommand GoToMyRentalsCommand { get; }
        public ICommand GoToPersonalInfoCommand { get; }
        public ICommand GoToChangePasswordCommand { get; }
        public ICommand GoToLogoutCommand { get; }
        public ICommand DeleteMyAccountCommand { get; }
        public ICommand GoToContactCommand { get; }

        public bool IsLoggedIn { get; set { field = value; OnPropertyChanged(); OnPropertyChanged(nameof(IsGuest)); } }
        public bool IsGuest => !IsLoggedIn;

        public async Task LoadProfileAsync()
        {
            if (IsBusy) return;
            IsLoggedIn = await _tokenService.IsAuthenticatedAsync();
        }

        private async Task LogoutAsync()
        {
            if (IsBusy) return;
            try
            {
                IsBusy = true;
                var refreshToken = await _tokenService.GetValidRefreshTokenAsync();
                if (!string.IsNullOrWhiteSpace(refreshToken))
                {
                    var refreshTokenRequestDto = new RefreshTokenRequestDto
                    {
                        RefreshToken = refreshToken
                    };
                    await _authService.LogoutAsync(refreshTokenRequestDto);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message);
            }
            finally
            {
                _tokenService.ClearToken();
                IsLoggedIn = false;
                IsBusy = false;
            }
            await _dialogService.ShowAlertAsync("Başarılı", "Başarıyla çıkış yapıldı.");
        }

        private async Task DeleteMyAccountAsync()
        {
            if (IsBusy) return;
            bool isConfirmed = await _dialogService.ShowConfirmationAsync("Uyarı", "Hesabınızı silmek istediğinize emin misiniz? Bu işlem geri alınamaz.");
            if (!isConfirmed)
            {
                return;
            }
            try
            {
                IsBusy = true;
                var result = await _userService.DeleteMyAccountAsync();
                if (!result.Success)
                {
                    await _dialogService.ShowAlertAsync("Hata", result.Message ?? "Hesap silme işlemi başarısız oldu.");
                    return;
                }
                _tokenService.ClearToken();
                IsLoggedIn = false;
                await _dialogService.ShowAlertAsync("Başarılı", "Hesabınız başarıyla silindi ve çıkış yapıldı.");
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
    }
}