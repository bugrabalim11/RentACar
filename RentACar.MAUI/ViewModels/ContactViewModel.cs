using RentACar.MAUI.Extensions;
using RentACar.MAUI.Models;
using RentACar.MAUI.Services.Abstract;
using System.Collections.ObjectModel;
using System.Net.Mail;
using System.Windows.Input;

namespace RentACar.MAUI.ViewModels
{
    public class ContactViewModel : BaseViewModel
    {
        private readonly IContactInfoService _contactInfoService;
        private readonly IContactMessageService _contactMessageService;
        private readonly IDialogService _dialogService;

        public ContactViewModel(IContactInfoService contactInfoService, IContactMessageService contactMessageService, IDialogService dialogService)
        {
            _contactInfoService = contactInfoService;
            _contactMessageService = contactMessageService;
            _dialogService = dialogService;
            SendMessageCommand = new Command(async () => await SendMessageAsync());
        }

        public ICommand SendMessageCommand { get; }

        public ObservableCollection<ContactInfoResultDto> ContactInfos { get; } = new();
        public bool HasContactInfos { get; set { field = value; OnPropertyChanged(); } }
        public bool ShowEmptyContactMessage { get; set { field = value; OnPropertyChanged(); } }
        public string Name { get; set { field = value; OnPropertyChanged(); } } = string.Empty;
        public string Subject { get; set { field = value; OnPropertyChanged(); } } = string.Empty;
        public string Email { get; set { field = value; OnPropertyChanged(); } } = string.Empty;
        public string Message { get; set { field = value; OnPropertyChanged(); } } = string.Empty;

        public async Task LoadContactInfosAsync()
        {
            if (IsBusy) return;
            try
            {
                IsBusy = true;
                ContactInfos.Clear();
                HasContactInfos = false;
                ShowEmptyContactMessage = false;
                var result = await _contactInfoService.GetAllContactInfosAsync();
                if (!result.Success || result.Data == null)
                {
                    ShowEmptyContactMessage = true;
                    return;
                }
                foreach (var contactInfo in result.Data)
                {
                    ContactInfos.Add(contactInfo);
                }
                HasContactInfos = ContactInfos.Count > 0;
                ShowEmptyContactMessage = !HasContactInfos;
            }
            catch (Exception ex)
            {
                ShowEmptyContactMessage = true;
                System.Diagnostics.Debug.WriteLine(ex.Message);
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task SendMessageAsync()
        {
            if (IsBusy) return;
            if (string.IsNullOrWhiteSpace(Name) || string.IsNullOrWhiteSpace(Message) || string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Subject))
            {
                await _dialogService.ShowAlertAsync("Uyarı", "Lütfen alanları boş geçmeyiniz.");
                return;
            }
            var trimmedEmail = Email.Trim();
            if (!MailAddress.TryCreate(trimmedEmail, out var mailAddress) || !mailAddress.Host.Contains("."))
            {
                await _dialogService.ShowAlertAsync("Uyarı", "Lütfen geçerli bir e-posta adresi girin.");
                return;
            }   
            var contactMessageCreateDto = new ContactMessageCreateDto
            {
                Email = trimmedEmail,
                Subject = Subject.Trim(),
                Message = Message.Trim(),
                Name = Name.Trim()
            };
            try
            {
                IsBusy = true;
                var result = await _contactMessageService.SendMessageAsync(contactMessageCreateDto);
                if (!result.Success)
                {
                    await _dialogService.ShowAlertAsync("Hata", result.Message ?? "Mesajınız gönderilirken bir hata oluştu.");
                    return;
                }
                await _dialogService.ShowAlertAsync("Başarılı", result.Message ?? "Mesajınız başarıyla gönderildi.");
                Email = string.Empty;
                Subject = string.Empty;
                Message = string.Empty;
                Name = string.Empty;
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
