using RentACar.MAUI.Services.Abstract;

namespace RentACar.MAUI.Services.Concrete
{
    /// <summary>
    /// MAUI pencere yapısı üzerinden kullanıcıya uyarı mesajları gösteren servis.
    /// </summary>
    public class DialogService : IDialogService
    {
        public async Task ShowAlertAsync(string title, string message, string cancel = "Tamam")
        {
            var page = Application.Current?.Windows.FirstOrDefault()?.Page;
            if (page == null)
            {
                return;
            }
            await page.DisplayAlertAsync(title, message, cancel);
        }

        public async Task<bool> ShowConfirmationAsync(string title, string message, string accept = "Evet", string cancel = "Hayır")
        {
            var page = Application.Current?.Windows.FirstOrDefault()?.Page;
            if (page == null)
            {
                return false;
            }
            return await page.DisplayAlertAsync(title, message, accept, cancel);
        }
    }
}
