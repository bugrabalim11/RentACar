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

        public LoginViewModel(IAuthService authService, IDialogService dialogService, ITokenService tokenService)
        {
            _authService = authService;
            _dialogService = dialogService;
            _tokenService = tokenService;
            LoginCommand = new Command(async () => await PerformLoginAsync());
            GoToRegisterCommand = new Command(async () => await Shell.Current.GoToAsync(nameof(RegisterView)));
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
                Email = this.Email,
                Password = this.Password
            };

            try
            {
                IsBusy = true;
                var responseDto = await _authService.LoginAsync(requestDto);
                if (responseDto != null)
                {
                    await _tokenService.SaveTokenAsync(responseDto.Token, responseDto.Expiration);
                    await Shell.Current.GoToAsync("..");
                }
                else
                {
                    await _dialogService.ShowAlertAsync("Hata", "E-posta veya şifre hatalı!", "Tekrar Dene");
                }
            }
            catch (Exception ex)
            {
                await _dialogService.ShowAlertAsync("Bağlantı Hatası", $"Sunucuya ulaşılamadı. Detay:{ex.Message}");
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}