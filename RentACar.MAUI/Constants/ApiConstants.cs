namespace RentACar.MAUI.Constants
{
    /// <summary>
    /// Uygulamanın API bağlantı adresi ve zaman aşımı gibi merkezi HTTP sabitlerini tutar
    /// </summary>
    public static class ApiConstants
    {
#if DEBUG
        public const string BaseUrl = "https://10.0.2.2:7085/";
#else
        public const string BaseUrl = "https://api.rentacar.com/"; // Canlıya alınca gerçek alan adı gelecek
#endif

        public static readonly TimeSpan Timeout = TimeSpan.FromSeconds(15);
    }
}
