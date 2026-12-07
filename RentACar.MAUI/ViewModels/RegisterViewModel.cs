using RentACar.MAUI.Models;
using RentACar.MAUI.Services.Abstract;
using System.Windows.Input;

namespace RentACar.MAUI.ViewModels
{
    public class RegisterViewModel : BaseViewModel
    {
        private readonly IAuthService _authService;
        private readonly IDialogService _dialogService;
        private readonly ITokenService _tokenService;

        public RegisterViewModel(IAuthService authService, IDialogService dialogService, ITokenService tokenService)
        {
            _authService = authService;
            _dialogService = dialogService;
            _tokenService = tokenService;
            RegisterCommand = new Command(async () => await PerformRegisterAsync());
            GoToLoginCommand = new Command(async () => await Shell.Current.GoToAsync(".."));
        }
        public ICommand RegisterCommand { get; }
        public ICommand GoToLoginCommand { get; }

        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;

        private async Task PerformRegisterAsync()
        {
            if (IsBusy) return;
            if (string.IsNullOrWhiteSpace(FirstName) || string.IsNullOrWhiteSpace(LastName) || string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Password))
            {
                await _dialogService.ShowAlertAsync("Uyarı", "Lütfen tüm alanları doldurunuz!");
                return;
            }

            var requestDto = new RegisterRequestDto
            {
                FirstName = this.FirstName.Trim(),
                LastName = this.LastName.Trim(),
                Email = this.Email.Trim(),
                Password = this.Password
            };

            try
            {
                IsBusy = true;
                var result = await _authService.RegisterAsync(requestDto);
                if (result.Success && result.Data != null)
                {
                    await _tokenService.SaveTokenAsync(result.Data.Token, result.Data.Expiration);
                    await Shell.Current.GoToAsync("../..");
                }
                else
                {
                    await _dialogService.ShowAlertAsync("Kayıt Hatası", result.Message ?? "Kayıt işlemi başarısız oldu!");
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
