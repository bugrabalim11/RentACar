using RentACar.MAUI.Services.Abstract;
using System.Net;
using System.Net.Http.Headers;

namespace RentACar.MAUI.Handlers
{
    /// <summary>
    /// API'a giden HTTP isteklerine ITokenService üzerinden geçerli JWT token'ı ekleyen
    /// ve 401 Unauthorized yanıtı alındığında oturum token'ını temizleyen ara katman.
    /// </summary>
    public class AuthHeaderHandler : DelegatingHandler
    {
        private readonly ITokenService _tokenService;

        public AuthHeaderHandler(ITokenService tokenService)
        {
            _tokenService = tokenService;
        }

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            var token = await _tokenService.GetValidTokenAsync();
            if (!string.IsNullOrWhiteSpace(token))
            {
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }

            var response = await base.SendAsync(request, cancellationToken);
            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                _tokenService.ClearToken();
            }
            return response;
        }
    }
}
