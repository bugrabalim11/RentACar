using RentACar.MAUI.Services.Abstract;
using System.Globalization;

namespace RentACar.MAUI.Services.Concrete
{
    public class TokenService : ITokenService
    {
        private const string AuthToken = "AuthToken";
        private const string AuthTokenExpiration = "AuthTokenExpiration";

        public void ClearToken()
        {
            SecureStorage.Default.Remove(AuthToken);
            SecureStorage.Default.Remove(AuthTokenExpiration);
        }

        public async Task<string?> GetValidTokenAsync()
        {
            var token = await SecureStorage.Default.GetAsync(AuthToken);
            if (string.IsNullOrWhiteSpace(token))
            {
                ClearToken();
                return null;
            }

            var expirationString = await SecureStorage.Default.GetAsync(AuthTokenExpiration);
            if (string.IsNullOrWhiteSpace(expirationString) || !DateTime.TryParse(expirationString, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out DateTime expirationUtc))
            {
                ClearToken();
                return null;
            }
            if (DateTime.UtcNow.AddSeconds(30) >= expirationUtc)
            {
                ClearToken();
                return null;
            }
            return token;
        }

        public async Task<bool> IsAuthenticatedAsync()
        {
            return await GetValidTokenAsync() != null;
        }

        public async Task SaveTokenAsync(string token, DateTime expiration)
        {
            await SecureStorage.Default.SetAsync(AuthToken, token);
            var stringExpiration = expiration.ToUniversalTime().ToString("O"); // "O" => Round-trip / ISO-8601 standardı uluslararası standartta metne çevirir.
            await SecureStorage.Default.SetAsync(AuthTokenExpiration, stringExpiration);
        }
    }
}
