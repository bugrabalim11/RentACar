using System.Diagnostics;

namespace RentACar.MAUI.Extensions
{
    public static class ExceptionExtensions
    {
        /// <summary>
        /// Yakalanan teknik hatanın detayını Debug çıktısına loglar ve hata türüne göre kullanıcıya gösterilebilecek 
        /// sade Türkçe bir mesaj üretir.
        /// </summary>
        /// <param name="ex">catch bloğunda yakalanan istisna (hata) nesnesi.</param>
        /// <returns>Zaman aşımı, ağ hatası veya genel durumlara göre belirlenen kullanıcı dostu Türkçe hata mesajı.</returns>
        public static string ToUserFriendlyMessage(this Exception ex)
        {
            Debug.WriteLine($"[Uygulama Hatası] Tip: {ex.GetType().Name} | Detay: {ex.Message}");
            return ex switch
            {
                TaskCanceledException => "Sunucu yanıt vermedi. Bağlantınızı kontrol edip tekrar deneyin.",
                HttpRequestException => "Sunucuya ulaşılamıyor. İnternet bağlantınızı kontrol edin.",
                _ => "Beklenmeyen bir hata oluştu. Lütfen tekrar deneyin."
            };
        }
    }
}
