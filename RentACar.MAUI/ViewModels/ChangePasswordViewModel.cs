using RentACar.MAUI.Extensions;
using RentACar.MAUI.Models;
using RentACar.MAUI.Services.Abstract;
using System.Windows.Input;

namespace RentACar.MAUI.ViewModels
{
    public class ChangePasswordViewModel : BaseViewModel
    {
        private readonly IAuthService _authService;
        private readonly IDialogService _dialogService;
        private readonly INavigationService _navigationService;

        public ChangePasswordViewModel(IAuthService authService, IDialogService dialogService, INavigationService navigationService)
        {
            _authService = authService;
            _dialogService = dialogService;
            _navigationService = navigationService;
            ChangePasswordCommand = new Command(async () => await PerformChangePasswordAsync());
        }

        public ICommand ChangePasswordCommand { get; }

        public string OldPassword { get; set; } = string.Empty;
        public string NewPassword { get; set; } = string.Empty;
        public string ConfirmPassword { get; set; } = string.Empty;

        private async Task PerformChangePasswordAsync()
        {
            if (IsBusy) return;
            if (string.IsNullOrWhiteSpace(OldPassword) || string.IsNullOrWhiteSpace(NewPassword) || string.IsNullOrWhiteSpace(ConfirmPassword))
            {
                await _dialogService.ShowAlertAsync("Uyarı", "Lütfen alanları doldurunuz!");
                return;
            }
            if (OldPassword == NewPassword)
            {
                await _dialogService.ShowAlertAsync("Uyarı", "Eski şifre yeni şifre ile aynı olamaz!");
                return;
            }
            if (NewPassword != ConfirmPassword)
            {
                await _dialogService.ShowAlertAsync("Uyarı", "Şifre tekrarı hatalı!");
                return;
            }

            var userChangePasswordDto = new UserChangePasswordDto
            {
                NewPassword = NewPassword,
                OldPassword = OldPassword
            };

            try
            {
                IsBusy = true;
                var result = await _authService.ChangePasswordAsync(userChangePasswordDto);
                if (!result.Success)
                {
                    await _dialogService.ShowAlertAsync("Hata", result.Message ?? "Şifre değiştirme işlemi başarısız oldu.");
                    return;
                }
                await _dialogService.ShowAlertAsync("Başarılı", result.Message ?? "Şifre başarıyla güncellendi.");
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
