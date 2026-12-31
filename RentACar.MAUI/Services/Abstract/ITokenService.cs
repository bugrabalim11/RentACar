namespace RentACar.MAUI.Services.Abstract
{
    public interface ITokenService
    {
        Task SaveTokenAsync(string token, DateTime expiration, string refreshToken, DateTime refreshTokenExpiration);
        Task<string?> GetValidTokenAsync();
        Task<bool> IsAuthenticatedAsync();
        void ClearToken();
        Task<string?> GetValidRefreshTokenAsync();
    }
}
