namespace RentACar.MAUI.Services.Abstract
{
    /// <summary>
    /// Sayfalar arası yönlendirme ve geri dönüş işlemlerini soyutlayan navigasyon servisi sözleşmesi.
    /// </summary>
    public interface INavigationService
    {
        Task NavigateToAsync(string route, IDictionary<string, object>? parameters = null);
        Task GoBackAsync(int steps = 1);
    }
}
