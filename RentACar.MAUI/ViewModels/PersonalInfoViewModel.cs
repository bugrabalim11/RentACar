using RentACar.MAUI.Models;
using RentACar.MAUI.Services.Abstract;
using System.Windows.Input;

namespace RentACar.MAUI.ViewModels
{
    public class PersonalInfoViewModel : BaseViewModel
    {
        private readonly IUserService _userService;
        private readonly IDialogService _dialogService;

        public PersonalInfoViewModel(IUserService userService, IDialogService dialogService)
        {
            _userService = userService;
            _dialogService = dialogService;
            UpdateProfileCommand = new Command(async () => await UpdateProfileAsync());
        }
        public ICommand UpdateProfileCommand { get; }

        public string FirstName { get; set { field = value; OnPropertyChanged(); } } = string.Empty;
        public string LastName { get; set { field = value; OnPropertyChanged(); } } = string.Empty;
        public string Email { get; set { field = value; OnPropertyChanged(); } } = string.Empty;

        public async Task LoadProfileAsync()
        {
            if (IsBusy) return;
            try
            {
                IsBusy = true;
                var myProfileResponse = await _userService.GetMyProfileAsync();
                if (!myProfileResponse.Success || myProfileResponse.Data == null)
                {
                    await _dialogService.ShowAlertAsync("Hata", myProfileResponse.Message ?? "Profil bilgileri çekilemedi.");
                    return;
                }
                FirstName = myProfileResponse.Data.FirstName;
                LastName = myProfileResponse.Data.LastName;
                Email = myProfileResponse.Data.Email;
            }
            catch (Exception ex)
            {
                await _dialogService.ShowAlertAsync("Hata", $"Profil getirme işlemi sırasında hata oluştu: {ex.Message}");
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task UpdateProfileAsync()
        {
            if (IsBusy) return;
            if (string.IsNullOrWhiteSpace(FirstName) || string.IsNullOrWhiteSpace(LastName) || string.IsNullOrWhiteSpace(Email))
            {
                await _dialogService.ShowAlertAsync("Hata", "Lütfen tüm alanları eksiksiz doldurun.");
                return;
            }
            try
            {
                IsBusy = true;
                var userProfileUpdate = new UserProfileUpdateDto
                {
                    FirstName = FirstName.Trim(),
                    LastName = LastName.Trim(),
                    Email = Email.Trim()
                };
                var updateMyProfileResult = await _userService.UpdateMyProfileAsync(userProfileUpdate);
                if (!updateMyProfileResult.Success)
                {
                    await _dialogService.ShowAlertAsync("Hata", updateMyProfileResult.Message ?? "Profil bilgileri güncellenirken hata oluştu.");
                    return;
                }
                await _dialogService.ShowAlertAsync("Başarılı", updateMyProfileResult.Message ?? "Profil bilgileriniz güncellendi.");
                await Shell.Current.GoToAsync("..");

            }
            catch (Exception ex)
            {
                await _dialogService.ShowAlertAsync("Hata", $"Profil güncelleme işlemi sırasında hata oluştu: {ex.Message}");
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}
