namespace RentACar.MAUI.Services.Abstract
{
    public interface ITokenRefreshService
    {
        Task<string?> RefreshTokenAccessAsync(string? failedAccessToken = null, CancellationToken cancellationToken = default);
    }
}
