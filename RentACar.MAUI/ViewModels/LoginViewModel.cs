using RentACar.MAUI.Models;
using RentACar.MAUI.Services.Abstract;
using System.Windows.Input;

namespace RentACar.MAUI.ViewModels
{
    public class LoginViewModel: BaseViewModel
    {
        private readonly IAuthService _authService;
        private readonly IDialogService _dialogService;

        public LoginViewModel(IAuthService authService, IDialogService dialogService)
        {
            _authService = authService;
            _dialogService = dialogService;
            LoginCommand = new Command(async () => await PerformLoginAsync());
        }
        public ICommand LoginCommand { get; }

        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;

        private async Task PerformLoginAsync()
        {
            if(IsBusy) return;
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
                    await SecureStorage.Default.SetAsync("AuthToken", responseDto.Token);

                    MainThread.BeginInvokeOnMainThread(() =>
                    {
                        if (Application.Current?.Windows.Count > 0)
                        {
                            Application.Current?.Windows[0].Page = new AppShell();
                        }
                    });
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