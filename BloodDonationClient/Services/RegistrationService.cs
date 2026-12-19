// File: BloodDonationClient/Services/RegistrationService.cs

using BloodDonationClient.Models;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace BloodDonationClient.Services
{
    public class RegistrationService
    {
        private readonly HttpClient _httpClient;

        public string LastErrorMessage { get; private set; } = string.Empty;

        public RegistrationService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        // Register for an event
        public async Task<bool> RegisterForEventAsync(int eventId)
        {
            var result = await RegisterWithResultAsync(eventId);
            LastErrorMessage = result.ErrorMessage;
            return result.Success;
        }

        public async Task<ApiResult> RegisterWithResultAsync(int eventId)
        {
            try
            {
                LastErrorMessage = string.Empty;
                var createDto = new CreateRegistrationDto
                {
                    EventId = eventId
                };

                var response = await _httpClient.PostAsJsonAsync("api/registrations", createDto);

                if (response.IsSuccessStatusCode)
                {
                    return ApiResult.Ok();
                }

                // Specifically extract 400 Bad Request (duplicate registration or validation message)
                var rawError = await response.Content.ReadAsStringAsync();
                var cleanError = !string.IsNullOrWhiteSpace(rawError)
                    ? rawError.Trim('"', ' ', '\r', '\n')
                    : (response.StatusCode == System.Net.HttpStatusCode.BadRequest
                        ? "You are already registered for this event or registration criteria was not met."
                        : "Failed to complete registration.");

                LastErrorMessage = cleanError;
                return ApiResult.Fail(cleanError, (int)response.StatusCode);
            }
            catch (Exception ex)
            {
                var error = $"Network error during registration: {ex.Message}";
                LastErrorMessage = error;
                return ApiResult.Fail(error, 500);
            }
        }

        // Get user's registrations
        public async Task<List<RegistrationDto>> GetMyRegistrationsAsync()
        {
            try
            {
                LastErrorMessage = string.Empty;
                var response = await _httpClient.GetAsync("api/registrations/my");
                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadFromJsonAsync<List<RegistrationDto>>() ?? new List<RegistrationDto>();
                }

                LastErrorMessage = "Failed to fetch personal registrations.";
                return new List<RegistrationDto>();
            }
            catch (Exception ex)
            {
                LastErrorMessage = $"Network error: {ex.Message}";
                return new List<RegistrationDto>();
            }
        }

        // Get all registrations (admin)
        public async Task<List<RegistrationDto>> GetAllRegistrationsAsync()
        {
            try
            {
                LastErrorMessage = string.Empty;
                var response = await _httpClient.GetAsync("api/registrations");
                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadFromJsonAsync<List<RegistrationDto>>() ?? new List<RegistrationDto>();
                }

                LastErrorMessage = "Failed to fetch all registrations.";
                return new List<RegistrationDto>();
            }
            catch (Exception ex)
            {
                LastErrorMessage = $"Network error: {ex.Message}";
                return new List<RegistrationDto>();
            }
        }

        // Delete a registration (user)
        public async Task<bool> DeleteRegistrationAsync(int id)
        {
            try
            {
                LastErrorMessage = string.Empty;
                var response = await _httpClient.DeleteAsync($"api/registrations/{id}");
                if (response.IsSuccessStatusCode)
                {
                    return true;
                }

                LastErrorMessage = await response.Content.ReadAsStringAsync();
                return false;
            }
            catch (Exception ex)
            {
                LastErrorMessage = $"Error deleting registration: {ex.Message}";
                return false;
            }
        }

        // Delete a registration (admin)
        public async Task<bool> AdminDeleteRegistrationAsync(int id)
        {
            try
            {
                LastErrorMessage = string.Empty;
                var response = await _httpClient.DeleteAsync($"api/registrations/admin/{id}");
                if (response.IsSuccessStatusCode)
                {
                    return true;
                }

                LastErrorMessage = await response.Content.ReadAsStringAsync();
                return false;
            }
            catch (Exception ex)
            {
                LastErrorMessage = $"Error deleting registration: {ex.Message}";
                return false;
            }
        }
    }
}
