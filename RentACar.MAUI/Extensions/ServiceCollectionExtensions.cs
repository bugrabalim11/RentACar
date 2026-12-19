using RentACar.MAUI.Constants;
using RentACar.MAUI.Handlers;

namespace RentACar.MAUI.Extensions
{
    public static class ServiceCollectionExtensions
    {
        /// <summary>
        /// Belirtilen servis için merkezi BaseAddress, Timeout, DEBUG SSL ayarı ve isteğe bağlı JWT handler ile HttpClient kaydi yapar
        /// </summary>
        /// <typeparam name="TInterface">Servis sözleşmesi (interface) tipi</typeparam>
        /// <typeparam name="TImplementation">Sözleşmeye uygulanan somut setvis sınıfı</typeparam>
        /// <param name="services">MAUI bağımlılık enjeksiyon (DI) servis koleksiyonu</param>
        /// <param name="requiresAuth">İsteklere JWT başlığı (AuthHeaderHandle) eklenip eklenmeyeceği (varsayılan true)</param>
        /// <returns>Zincirleme kayıt için güncellenmiş IServiceCollection örneği</returns>
        public static IServiceCollection AddApiClient<TInterface, TImplementation>(
            this IServiceCollection services,
            bool requiresAuth = true)
            where TInterface : class
            where TImplementation : class, TInterface
        {
            var clientBuilder = services.AddHttpClient<TInterface, TImplementation>(
                client =>
                {
                    client.BaseAddress = new Uri(ApiConstants.BaseUrl);
                    client.Timeout = ApiConstants.Timeout;
                });

            clientBuilder.ConfigurePrimaryHttpMessageHandler(() =>
            {
                var handler = new HttpClientHandler();
#if DEBUG
                handler.ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true;
#endif
                return handler;
            });

            if (requiresAuth)
            {
                clientBuilder.AddHttpMessageHandler<AuthHeaderHandler>();
            }

            return services;
        }
    }
}
