namespace RentACar.MAUI.Services.Abstract
{
    /// <summary>
    /// Kullanıcıya bilgi, uyarı ve onay pencereleri göstermek için merkezi arayüz.
    /// </summary>
    public interface IDialogService
    {
        Task ShowAlertAsync(string title, string message, string cancel = "Tamam");
        Task<bool> ShowConfirmationAsync(string title, string message, string accept = "Evet", string cancel= "Hayır");
    }
}
