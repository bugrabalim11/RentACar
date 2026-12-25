using RentACar.MAUI.Extensions;
using RentACar.MAUI.Models;
using RentACar.MAUI.Services.Abstract;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows.Input;

namespace RentACar.MAUI.ViewModels
{
    [QueryProperty(nameof(CarId), "CarId")]
    [QueryProperty(nameof(DailyPrice), "DailyPrice")]
    public class RentalViewModel : BaseViewModel
    {
        private readonly IRentalService _rentalService;
        private readonly IOfficeService _officeService;
        private readonly IDialogService _dialogService;
        private readonly INavigationService _navigationService;

        public RentalViewModel(IRentalService rentalService, IOfficeService officeService, IDialogService dialogService, INavigationService navigationService)
        {
            _rentalService = rentalService;
            _officeService = officeService;
            _dialogService = dialogService;
            _navigationService = navigationService;
            RentCarCommand = new Command(async () => await RentCarAsync());
        }

        public ICommand RentCarCommand { get; }

        public string DailyPrice { get; set { field = value; OnPropertyChanged(); OnPropertyChanged(nameof(TotalPrice)); } } = string.Empty;
        public int CarId { get; set; }

        public bool IsReturnDateSpecified
        {
            get;
            set
            {
                field = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(IsReturnDateNotSpecified));
                OnPropertyChanged(nameof(TotalPrice));
            }
        }
        public bool IsReturnDateNotSpecified => !IsReturnDateSpecified;

        public ObservableCollection<OfficeResultDto> Offices { get; } = new();
        public OfficeResultDto? SelectedPickUpOffice { get; set { field = value; OnPropertyChanged(); } }
        public OfficeResultDto? SelectedDropOffOffice { get; set { field = value; OnPropertyChanged(); } }
        public DateTime PickUpDate { get; set { field = value; OnPropertyChanged(); OnPropertyChanged(nameof(TotalPrice)); } } = DateTime.Today;
        public DateTime DropOffDate { get; set { field = value; OnPropertyChanged(); OnPropertyChanged(nameof(TotalPrice)); } } = DateTime.Today.AddDays(1);
        public decimal TotalPrice => CalculateTotalPrice();

        public string CardHolderName { get; set { field = value; OnPropertyChanged(); } } = string.Empty;
        public string CardNumber { get; set { field = value; OnPropertyChanged(); } } = string.Empty;
        public string CVV { get; set { field = value; OnPropertyChanged(); } } = string.Empty;
        public int ExpireMonth { get; set { field = value; OnPropertyChanged(); } }
        public int ExpireYear { get; set { field = value; OnPropertyChanged(); } }

        private async Task RentCarAsync()
        {
            if (IsBusy) return;
            if (SelectedPickUpOffice == null || SelectedDropOffOffice == null)
            {
                await _dialogService.ShowAlertAsync("Hata", "Lütfen hem alım hem de bırakma ofisini seçin.");
                return;
            }
            if (IsReturnDateSpecified && PickUpDate.Date >= DropOffDate.Date)
            {
                await _dialogService.ShowAlertAsync("Hata", "Bırakma tarihi, alım tarihinden sonra olmalıdır.");
                return;
            }
            if (TotalPrice <= 0)
            {
                await _dialogService.ShowAlertAsync("Hata", "Toplam fiyat negatif bir değer olamaz.");
                return;
            }
            if (string.IsNullOrWhiteSpace(CardHolderName) || string.IsNullOrWhiteSpace(CardNumber) || string.IsNullOrWhiteSpace(CVV) || ExpireMonth <= 0 || ExpireYear <= 0)
            {
                await _dialogService.ShowAlertAsync("Hata", "Lütfen ödeme bilgilerini eksiksiz doldurun.");
                return;
            }
            try
            {
                IsBusy = true;
                var rentalRequest = new RentalCreateDto
                {
                    CarId = CarId,
                    PickUpOfficeId = SelectedPickUpOffice.Id,
                    DropOffOfficeId = SelectedDropOffOffice.Id,
                    RentDate = DateTime.SpecifyKind(PickUpDate.Date, DateTimeKind.Utc),
                    ReturnDate = IsReturnDateSpecified
                        ? DateTime.SpecifyKind(DropOffDate.Date, DateTimeKind.Utc)
                        : null,
                    CreditCardInformation = new CreditCardInformationDto
                    {
                        CardHolderFullName = CardHolderName,
                        CardNumber = CardNumber,
                        Cvv = CVV,
                        ExpireMonth = ExpireMonth,
                        ExpireYear = ExpireYear
                    }
                };

                var rentalResponse = await _rentalService.CreateRentalAsync(rentalRequest);
                if (!rentalResponse.Success)
                {
                    await _dialogService.ShowAlertAsync("Hata", rentalResponse.Message ?? "Araç kiralama işlemi başarısız oldu.");
                    return;
                }
                await _dialogService.ShowAlertAsync("Başarılı", rentalResponse.Message ?? "Araç kiralama işlemi başarıyla tamamlandı.");
                await _navigationService.GoBackAsync(2);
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
        public async Task LoadOfficesAsync()
        {
            if (IsBusy) return;
            try
            {
                IsBusy = true;
                var officesResponse = await _officeService.GetAllOfficesAsync();
                if (!officesResponse.Success || officesResponse.Data == null)
                {
                    await _dialogService.ShowAlertAsync("Hata", officesResponse.Message ?? "Ofisler getirilemedi.");
                    return;
                }
                Offices.Clear();
                foreach (var office in officesResponse.Data)
                {
                    Offices.Add(office);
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

        private decimal CalculateTotalPrice()
        {
            if (!decimal.TryParse(DailyPrice, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal dailyPrice))
            {
                return 0;
            }
            if (!IsReturnDateSpecified) return dailyPrice;
            if (PickUpDate.Date >= DropOffDate.Date)
            {
                return 0;
            }
            var rentalDays = (DropOffDate.Date - PickUpDate.Date).Days;
            return rentalDays * dailyPrice;

        }
    }
}
