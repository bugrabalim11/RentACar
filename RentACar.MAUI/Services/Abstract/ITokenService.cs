namespace RentACar.MAUI.Services.Abstract
{
    public interface ITokenService
    {
        Task SaveTokenAsync(string token, DateTime expiration);
        Task<string?> GetValidTokenAsync();
        Task<bool> IsAuthenticatedAsync();
        void ClearToken();
    }
}
