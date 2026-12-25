using RentACar.MAUI.Extensions;
using RentACar.MAUI.Models;
using RentACar.MAUI.Services.Abstract;
using System.Windows.Input;

namespace RentACar.MAUI.ViewModels
{
    public class PersonalInfoViewModel : BaseViewModel
    {
        private readonly IUserService _userService;
        private readonly IDialogService _dialogService;
        private readonly ICustomerService _customerService;
        private readonly INavigationService _navigationService;

        public PersonalInfoViewModel(IUserService userService, IDialogService dialogService, ICustomerService customerService, INavigationService navigationService)
        {
            _userService = userService;
            _dialogService = dialogService;
            _customerService = customerService;
            _navigationService = navigationService;
            UpdateProfileCommand = new Command(async () => await UpdateProfileAsync());
            SaveCustomerProfileCommand = new Command(async () => await SaveCustomerProfileAsync());
        }
        public ICommand UpdateProfileCommand { get; }
        public ICommand SaveCustomerProfileCommand { get; }

        public bool HasCustomerProfile { get; set { field = value; OnPropertyChanged(); OnPropertyChanged(nameof(CustomerButtonText)); } }
        public string CustomerButtonText => HasCustomerProfile ? "Sürücü Bilgilerini Güncelle" : "Sürücü Bilgilerini Kaydet";

        public string FirstName { get; set { field = value; OnPropertyChanged(); } } = string.Empty;
        public string LastName { get; set { field = value; OnPropertyChanged(); } } = string.Empty;
        public string Email { get; set { field = value; OnPropertyChanged(); } } = string.Empty;
        public string NationalIdentity { get; set { field = value; OnPropertyChanged(); } } = string.Empty;
        public string DrivingLicenseYear { get; set { field = value; OnPropertyChanged(); } } = string.Empty;
        public int TotalRentals { get; set { field = value; OnPropertyChanged(); } }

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

                var customerResponse = await _customerService.GetMyCustomerProfileAsync();
                if (customerResponse.Success && customerResponse.Data != null)
                {
                    HasCustomerProfile = true;
                    NationalIdentity = customerResponse.Data.NationalIdentity;
                    DrivingLicenseYear = customerResponse.Data.DrivingLicenseYear.ToString();
                    TotalRentals = customerResponse.Data.TotalRentals;
                }
                else
                {
                    HasCustomerProfile = false;
                    TotalRentals = 0;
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

        private async Task SaveCustomerProfileAsync()
        {
            if (IsBusy) return;
            if (string.IsNullOrWhiteSpace(NationalIdentity) || NationalIdentity.Trim().Length != 11)
            {
                await _dialogService.ShowAlertAsync("Hata", "TC Kimlik numarası boş geçilemez ve 11 haneli olmalıdır.");
                return;
            }
            if (string.IsNullOrWhiteSpace(DrivingLicenseYear) || !int.TryParse(DrivingLicenseYear.Trim(), out int licenceYear))
            {
                await _dialogService.ShowAlertAsync("Hata", "Lütfen ehliyet yılını doğru doldurunuz.");
                return;
            }
            try
            {
                IsBusy = true;
                if (HasCustomerProfile)
                {
                    var customerUpdateMyProfile = new CustomerUpdateMyProfileDto
                    {
                        NationalIdentity = NationalIdentity.Trim(),
                        DrivingLicenseYear = licenceYear
                    };
                    var result = await _customerService.UpdateMyProfileAsync(customerUpdateMyProfile);
                    if (!result.Success)
                    {
                        await _dialogService.ShowAlertAsync("Hata", result.Message ?? "Sürücü bilgileriniz güncellenemedi.");
                        return;
                    }
                    await _dialogService.ShowAlertAsync("Başarılı", result.Message ?? "Sürücü bilgileriniz güncellendi.");
                }
                else
                {
                    var customerCreate = new CustomerCreateDto
                    {
                        NationalIdentity = NationalIdentity.Trim(),
                        DrivingLicenseYear = licenceYear
                    };
                    var result = await _customerService.AddAsync(customerCreate);
                    if (!result.Success)
                    {
                        await _dialogService.ShowAlertAsync("Hata", result.Message ?? "Sürücü bilgileriniz kaydedilemedi.");
                        return;
                    }
                    HasCustomerProfile = true;
                    await _dialogService.ShowAlertAsync("Başarılı", result.Message ?? "Sürücü bilgileriniz başarıyla kaydedildi.");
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
    }
}
