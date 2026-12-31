using RentACar.MAUI.Models;
using RentACar.MAUI.Services.Abstract;
using System.Net;
using System.Net.Http.Json;

namespace RentACar.MAUI.Services.Concrete
{
    public class TokenRefreshService : ITokenRefreshService
    {
        private readonly HttpClient _httpClient;
        private readonly ITokenService _tokenService;
        private static readonly SemaphoreSlim _refreshLock = new(1, 1);

        public TokenRefreshService(HttpClient httpClient, ITokenService tokenService)
        {
            _httpClient = httpClient;
            _tokenService = tokenService;
        }

        public async Task<string?> RefreshTokenAccessAsync(string? failedAccessToken = null, CancellationToken cancellationToken = default)
        {
            await _refreshLock.WaitAsync(cancellationToken);
            try
            {
                var currentToken = await _tokenService.GetValidTokenAsync();
                if (!string.IsNullOrWhiteSpace(currentToken) && currentToken != failedAccessToken)
                {
                    return currentToken;
                }

                var refreshToken = await _tokenService.GetValidRefreshTokenAsync();
                if (string.IsNullOrWhiteSpace(refreshToken))
                {
                    return null;
                }

                var RefreshTokenRequestDto = new RefreshTokenRequestDto
                {
                    RefreshToken = refreshToken
                };

                using var response = await _httpClient.PostAsJsonAsync("api/auths/refresh-token", RefreshTokenRequestDto, cancellationToken);
                if (!response.IsSuccessStatusCode)
                {
                    if (response.StatusCode == HttpStatusCode.BadRequest || response.StatusCode == HttpStatusCode.Unauthorized)
                    {
                        _tokenService.ClearToken();
                    }
                    return null;
                }

                var tokenData = await response.Content.ReadFromJsonAsync<TokenResponseDto>(cancellationToken: cancellationToken);
                if (tokenData == null || string.IsNullOrWhiteSpace(tokenData.Token) || string.IsNullOrWhiteSpace(tokenData.RefreshToken))
                {
                    return null;
                }

                await _tokenService.SaveTokenAsync(tokenData.Token, tokenData.Expiration, tokenData.RefreshToken, tokenData.RefreshTokenExpiration);
                return tokenData.Token;
            }
            finally
            {
                _refreshLock.Release();
            }
        }
    }
}
