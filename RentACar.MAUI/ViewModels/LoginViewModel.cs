using RentACar.MAUI.Extensions;
using RentACar.MAUI.Models;
using RentACar.MAUI.Services.Abstract;
using RentACar.MAUI.Views;
using System.Windows.Input;

namespace RentACar.MAUI.ViewModels
{
    public class LoginViewModel : BaseViewModel
    {
        private readonly IAuthService _authService;
        private readonly IDialogService _dialogService;
        private readonly ITokenService _tokenService;
        private readonly INavigationService _navigationService;

        public LoginViewModel(IAuthService authService, IDialogService dialogService, ITokenService tokenService, INavigationService navigationService)
        {
            _authService = authService;
            _dialogService = dialogService;
            _tokenService = tokenService;
            _navigationService = navigationService;
            LoginCommand = new Command(async () => await PerformLoginAsync());
            GoToRegisterCommand = new Command(async () => await _navigationService.NavigateToAsync(nameof(RegisterView)));
        }
        public ICommand LoginCommand { get; }
        public ICommand GoToRegisterCommand { get; }

        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;

        private async Task PerformLoginAsync()
        {
            if (IsBusy) return;
            if (string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Password))
            {
                await _dialogService.ShowAlertAsync("Uyarı", "Lütfen e-posta ve şifre alanlarını doldurunuz!");
                return;
            }

            var requestDto = new LoginRequestDto
            {
                Email = this.Email.Trim(),
                Password = this.Password
            };

            try
            {
                IsBusy = true;
                var result = await _authService.LoginAsync(requestDto);
                if (!result.Success || result.Data == null)
                {
                    await _dialogService.ShowAlertAsync("Giriş Hatası", result.Message ?? "Giriş işlemi başarısız oldu!");
                    return;
                }
                await _tokenService.SaveTokenAsync(result.Data.Token, result.Data.Expiration, result.Data.RefreshToken, result.Data.RefreshTokenExpiration);
                await _navigationService.GoBackAsync();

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