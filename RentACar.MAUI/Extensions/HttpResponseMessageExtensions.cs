using RentACar.MAUI.Models;
using System.Diagnostics;
using System.Net;
using System.Net.Http.Json;

namespace RentACar.MAUI.Extensions
{
    public static class HttpResponseMessageExtensions
    {
        /// <summary>
        /// Başarısız HTTP yanıtından hata mesajını çıkarır.
        /// </summary>
        /// <param name="httpResponseMessage">Hata dönen HTTP yanıt nesnesi.</param>
        /// <returns>Sunucudan veya durum kodundan üretilen kullanıcı dostu hata mesajı.</returns>
        public static async Task<string> ExtractErrorMessageAsync(this HttpResponseMessage httpResponseMessage)
        {
            try
            {
                var errorDetails = await httpResponseMessage.Content.ReadFromJsonAsync<ErrorDetails>();
                if (errorDetails?.ValidationErrors != null && errorDetails.ValidationErrors.Any())
                {
                    return string.Join(Environment.NewLine, errorDetails.ValidationErrors);
                }
                if (!string.IsNullOrWhiteSpace(errorDetails?.Message))
                {
                    return errorDetails.Message;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[HTTP Hata] Status: {httpResponseMessage.StatusCode} | Detay: {ex.Message}");
            }
            return httpResponseMessage.StatusCode switch
            {
                HttpStatusCode.Unauthorized => "Oturum süreniz dolmuş veya yetkiniz yok.",
                HttpStatusCode.Forbidden => "Bu işlem için yetkiniz yok.",
                HttpStatusCode.BadRequest => "Geçersiz istek.",
                HttpStatusCode.NotFound => "İstenen kaynak sunucuda bulunamadı.",
                HttpStatusCode.TooManyRequests => "Kısa sürede çok fazla istek gönderildi.",
                HttpStatusCode.InternalServerError => "Sunucu tarafında genel bir hata oluştu.",
                HttpStatusCode.ServiceUnavailable => "Sunucu geçici olarak hizmet dışı.",
                _ => $"Sunucu beklenmeyen bir hata döndü. (Hata Kodu: {(int)httpResponseMessage.StatusCode})"
            };
        }
    }
}
