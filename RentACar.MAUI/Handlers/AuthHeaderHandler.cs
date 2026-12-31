using RentACar.MAUI.Services.Abstract;
using System.Net;
using System.Net.Http.Headers;

namespace RentACar.MAUI.Handlers
{
    /// <summary>
    /// JWT ekleyen, süresi dolduğunda veya 401 alındığında sessizce yenileyen ara katman
    /// </summary>
    public class AuthHeaderHandler : DelegatingHandler
    {
        private readonly ITokenService _tokenService;
        private readonly ITokenRefreshService _tokenRefreshService;
        private static readonly string[] _anonymousAuthEndpoints = { "/api/auths/login", "/api/auths/register", "/api/auths/logout" };

        public AuthHeaderHandler(ITokenService tokenService, ITokenRefreshService tokenRefreshService)
        {
            _tokenService = tokenService;
            _tokenRefreshService = tokenRefreshService;
        }

        private static bool IsAnonymousAuthEndpoint(Uri? uri)
        {
            if (uri == null)
            {
                return false;
            }
            var path = uri.AbsolutePath.TrimEnd('/');
            return _anonymousAuthEndpoints.Any(endpoint =>
                path.EndsWith(endpoint, StringComparison.OrdinalIgnoreCase));
        }

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            if (IsAnonymousAuthEndpoint(request.RequestUri))
            {
                return await base.SendAsync(request, cancellationToken);
            }

            var token = await _tokenService.GetValidTokenAsync();

            if (string.IsNullOrWhiteSpace(token))
            {
                var refreshToken = await _tokenService.GetValidRefreshTokenAsync();
                if (!string.IsNullOrWhiteSpace(refreshToken))
                {
                    token = await _tokenRefreshService.RefreshTokenAccessAsync(cancellationToken: cancellationToken);
                }
            }

            if (!string.IsNullOrWhiteSpace(token))
            {
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }

            var response = await base.SendAsync(request, cancellationToken);

            if (response.StatusCode == HttpStatusCode.Unauthorized && !string.IsNullOrWhiteSpace(token))
            {
                var newToken = await _tokenRefreshService.RefreshTokenAccessAsync(failedAccessToken: token, cancellationToken: cancellationToken);
                if (!string.IsNullOrWhiteSpace(newToken))
                {
                    response.Dispose();
                    using var retryRequest = await CloneRequestAsync(request, cancellationToken);
                    retryRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", newToken);
                    return await base.SendAsync(retryRequest, cancellationToken);
                }
            }
            return response;
        }

        private static async Task<HttpRequestMessage> CloneRequestAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var clone = new HttpRequestMessage(request.Method, request.RequestUri)
            {
                Version = request.Version
            };

            if (request.Content != null)
            {
                var bytes = await request.Content.ReadAsByteArrayAsync(cancellationToken);
                clone.Content = new ByteArrayContent(bytes);
                foreach (var header in request.Content.Headers)
                {
                    clone.Content.Headers.TryAddWithoutValidation(header.Key, header.Value);
                }
            }

            foreach (var header in request.Headers)
            {
                if (string.Equals(header.Key, "Authorization", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }
                clone.Headers.TryAddWithoutValidation(header.Key, header.Value);
            }

            return clone;
        }
    }
}
