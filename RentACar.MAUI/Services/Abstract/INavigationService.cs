namespace RentACar.MAUI.Services.Abstract
{
    /// <summary>
    /// ayfalar arası yönlendirme ve çift tıklama koruması sağlayan navigasyon servisi sözleşmesi.
    /// </summary>
    public interface INavigationService
    {
        /// <summary>
        /// Verilen rotaya isteğe bağlı parametre sözlüğüyle asenkron geçiş yapar.
        /// </summary>
        /// <param name="route">Kısmına hedef sayfa adı</param>
        /// <param name="parameters">Taşınacak veri paketi</param>
        /// <returns></returns>
        Task NavigateToAsync(string route, IDictionary<string, object>? parameters = null);

        /// <summary>
        /// Gezinme yığınında varsayılan olarak bir önceki sayfaya geri döner.
        /// </summary>
        /// <param name="steps">Geri dönmek istediğimiz sayfa sayısı</param>
        /// <returns></returns>
        Task GoBackAsync(int steps = 1);
    }
}
