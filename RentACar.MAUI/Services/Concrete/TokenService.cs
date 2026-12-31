using RentACar.MAUI.Services.Abstract;
using System.Globalization;

namespace RentACar.MAUI.Services.Concrete
{
    public class TokenService : ITokenService
    {
        private const string AccessTokenKey = "AuthToken";
        private const string AccessTokenExpirationKey = "AuthTokenExpiration";
        private const string RefreshTokenKey = "RefreshToken";
        private const string RefreshTokenExpirationKey = "RefreshTokenExpiration";

        public void ClearToken()
        {
            SecureStorage.Default.Remove(AccessTokenKey);
            SecureStorage.Default.Remove(AccessTokenExpirationKey);
            SecureStorage.Default.Remove(RefreshTokenKey);
            SecureStorage.Default.Remove(RefreshTokenExpirationKey);
        }

        public async Task<string?> GetValidTokenAsync()
        {
            var token = await SecureStorage.Default.GetAsync(AccessTokenKey);

            if (string.IsNullOrWhiteSpace(token))
            {
                return null;
            }
            var expirationString = await SecureStorage.Default.GetAsync(AccessTokenExpirationKey);
            if (string.IsNullOrWhiteSpace(expirationString) || !DateTime.TryParse(expirationString, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out DateTime expirationUtc))
            {
                return null;
            }
            if (DateTime.UtcNow.AddSeconds(30) >= expirationUtc)
            {
                return null;
            }

            return token;
        }

        public async Task<bool> IsAuthenticatedAsync()
        {
            var token = await GetValidTokenAsync();
            if (!string.IsNullOrWhiteSpace(token))
            {
                return true;
            }
           
            var refreshToken=await GetValidRefreshTokenAsync();
            return !string.IsNullOrWhiteSpace(refreshToken);
        }

        public async Task<string?> GetValidRefreshTokenAsync()
        {
            var refreshToken = await SecureStorage.Default.GetAsync(RefreshTokenKey);

            if (string.IsNullOrWhiteSpace(refreshToken))
            {
                ClearToken();
                return null;
            }
            var refreshTokenExpirationString = await SecureStorage.Default.GetAsync(RefreshTokenExpirationKey);
            if (string.IsNullOrWhiteSpace(refreshTokenExpirationString) || !DateTime.TryParse(refreshTokenExpirationString, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out DateTime refreshTokenExpirationUtc))
            {
                ClearToken();
                return null;
            }
            if (DateTime.UtcNow.AddSeconds(30) >= refreshTokenExpirationUtc)
            {
                ClearToken();
                return null;
            }

            return refreshToken;
        }

        public async Task SaveTokenAsync(string token, DateTime expiration, string refreshToken, DateTime refreshTokenExpiration)
        {
            await SecureStorage.Default.SetAsync(AccessTokenKey, token);
            await SecureStorage.Default.SetAsync(RefreshTokenKey, refreshToken);

            var stringExpiration = expiration.ToUniversalTime().ToString("O"); // "O" => Round-trip / ISO-8601 standardı uluslararası standartta metne çevirir.
            var stringRefreshTokenExpiration = refreshTokenExpiration.ToUniversalTime().ToString("O");

            await SecureStorage.Default.SetAsync(AccessTokenExpirationKey, stringExpiration);
            await SecureStorage.Default.SetAsync(RefreshTokenExpirationKey, stringRefreshTokenExpiration);
        }
    }
}
