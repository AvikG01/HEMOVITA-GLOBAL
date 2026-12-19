// File: BloodDonationClient/Services/ApiAuthenticationStateProvider.cs

using Blazored.LocalStorage;
using Microsoft.AspNetCore.Components.Authorization;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace BloodDonationClient.Services
{
    public class ApiAuthenticationStateProvider : AuthenticationStateProvider
    {
        private readonly ILocalStorageService _localStorage;
        private static readonly AuthenticationState AnonymousState = 
            new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity()));

        public ApiAuthenticationStateProvider(ILocalStorageService localStorage)
        {
            _localStorage = localStorage;
        }

        public override async Task<AuthenticationState> GetAuthenticationStateAsync()
        {
            try
            {
                var savedToken = await _localStorage.GetItemAsync<string>("authToken");

                if (string.IsNullOrWhiteSpace(savedToken))
                {
                    return AnonymousState;
                }

                var claims = ParseAndValidateClaims(savedToken, out bool isExpired);
                if (isExpired || claims == null || !claims.Any())
                {
                    // Stale or expired token: purge from local storage
                    await _localStorage.RemoveItemAsync("authToken");
                    return AnonymousState;
                }

                // Explicitly define ClaimTypes.Name and ClaimTypes.Role to guarantee AuthorizeView checks succeed
                var identity = new ClaimsIdentity(claims, "jwt", ClaimTypes.Name, ClaimTypes.Role);
                var user = new ClaimsPrincipal(identity);

                return new AuthenticationState(user);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"[ApiAuthenticationStateProvider] Token validation error: {ex.Message}");
                return AnonymousState;
            }
        }

        public void NotifyUserAuthentication(string token)
        {
            var claims = ParseAndValidateClaims(token, out bool isExpired);
            if (isExpired || claims == null)
            {
                NotifyUserLogout();
                return;
            }

            var identity = new ClaimsIdentity(claims, "jwt", ClaimTypes.Name, ClaimTypes.Role);
            var user = new ClaimsPrincipal(identity);
            NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(user)));
        }

        public void NotifyUserLogout()
        {
            NotifyAuthenticationStateChanged(Task.FromResult(AnonymousState));
        }

        public async Task<bool> IsAuthenticatedAndValidAsync()
        {
            var state = await GetAuthenticationStateAsync();
            return state.User.Identity?.IsAuthenticated == true;
        }

        private IEnumerable<Claim> ParseAndValidateClaims(string jwt, out bool isExpired)
        {
            isExpired = false;
            try
            {
                var handler = new JwtSecurityTokenHandler();
                if (!handler.CanReadToken(jwt))
                {
                    return null;
                }

                var token = handler.ReadJwtToken(jwt);

                // Proactive Expiration Check (ClockSkew considered zero per backend config)
                if (token.ValidTo <= DateTime.UtcNow)
                {
                    isExpired = true;
                    return null;
                }

                var claims = new List<Claim>(token.Claims);

                // Map standard identity claims
                var nameIdClaim = token.Claims.FirstOrDefault(c => c.Type == JwtRegisteredClaimNames.NameId || c.Type == "nameid" || c.Type == "sub");
                if (nameIdClaim != null && !claims.Any(c => c.Type == ClaimTypes.NameIdentifier))
                {
                    claims.Add(new Claim(ClaimTypes.NameIdentifier, nameIdClaim.Value));
                }

                var uniqueNameClaim = token.Claims.FirstOrDefault(c => c.Type == JwtRegisteredClaimNames.UniqueName || c.Type == "unique_name");
                if (uniqueNameClaim != null && !claims.Any(c => c.Type == ClaimTypes.Name))
                {
                    claims.Add(new Claim(ClaimTypes.Name, uniqueNameClaim.Value));
                }

                var emailClaim = token.Claims.FirstOrDefault(c => c.Type == JwtRegisteredClaimNames.Email || c.Type == "email");
                if (emailClaim != null && !claims.Any(c => c.Type == ClaimTypes.Email))
                {
                    claims.Add(new Claim(ClaimTypes.Email, emailClaim.Value));
                }

                // Map Role Claim explicitly to ClaimTypes.Role for role-based authorization
                var roleClaims = token.Claims.Where(c => c.Type == "role" || c.Type == ClaimTypes.Role).ToList();
                foreach (var rc in roleClaims)
                {
                    if (rc.Type != ClaimTypes.Role)
                    {
                        claims.Add(new Claim(ClaimTypes.Role, rc.Value));
                    }
                }

                return claims;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"[ApiAuthenticationStateProvider] Failed to parse JWT claims: {ex.Message}");
                return null;
            }
        }
    }
}
