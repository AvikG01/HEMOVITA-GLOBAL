// File: BloodDonationClient/Services/AuthorizationMessageHandler.cs

using Blazored.LocalStorage;
using Microsoft.AspNetCore.Components;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;

namespace BloodDonationClient.Services
{
    public class AuthorizationMessageHandler : DelegatingHandler
    {
        private readonly ILocalStorageService _localStorage;
        private readonly NavigationManager _navigation;
        private readonly ApiAuthenticationStateProvider _authStateProvider;

        public AuthorizationMessageHandler(
            ILocalStorageService localStorage,
            NavigationManager navigation,
            ApiAuthenticationStateProvider authStateProvider)
        {
            _localStorage = localStorage;
            _navigation = navigation;
            _authStateProvider = authStateProvider;
        }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var token = await _localStorage.GetItemAsync<string>("authToken");

            if (!string.IsNullOrWhiteSpace(token))
            {
                // 1. Proactive Token Expiration Check
                if (IsTokenExpired(token))
                {
                    await HandleExpiredSessionAsync("session_expired");
                    return new HttpResponseMessage(HttpStatusCode.Unauthorized)
                    {
                        RequestMessage = request,
                        ReasonPhrase = "JWT token has expired locally."
                    };
                }

                // 2. Attach Bearer token to outgoing request
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }

            // 3. Dispatch HTTP request to Backend API
            var response = await base.SendAsync(request, cancellationToken);

            // 4. Reactive Interception of 401 Unauthorized (exclude /auth/login so credential errors can be shown)
            if (response.StatusCode == HttpStatusCode.Unauthorized && 
                request.RequestUri?.AbsolutePath.Contains("auth/login", StringComparison.OrdinalIgnoreCase) != true)
            {
                await HandleExpiredSessionAsync("unauthorized");
            }

            return response;
        }

        private bool IsTokenExpired(string jwt)
        {
            try
            {
                var handler = new JwtSecurityTokenHandler();
                if (handler.CanReadToken(jwt))
                {
                    var token = handler.ReadJwtToken(jwt);
                    return token.ValidTo <= DateTime.UtcNow;
                }
            }
            catch
            {
                return true;
            }
            return false;
        }

        private async Task HandleExpiredSessionAsync(string reason)
        {
            await _localStorage.RemoveItemAsync("authToken");
            _authStateProvider.NotifyUserLogout();

            var currentUri = _navigation.ToBaseRelativePath(_navigation.Uri);
            if (!string.IsNullOrEmpty(currentUri) && !currentUri.StartsWith("login", StringComparison.OrdinalIgnoreCase))
            {
                _navigation.NavigateTo($"/login?returnUrl={Uri.EscapeDataString(currentUri)}&reason={reason}", forceLoad: false);
            }
        }
    }
}
