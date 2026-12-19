// File: BloodDonationClient/Services/EventService.cs

using BloodDonationClient.Models;
using Microsoft.AspNetCore.Components.Authorization;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace BloodDonationClient.Services
{
    public class EventService
    {
        private readonly HttpClient _httpClient;
        private readonly AuthenticationStateProvider _authStateProvider;

        public string LastErrorMessage { get; private set; } = string.Empty;

        public EventService(HttpClient httpClient, AuthenticationStateProvider authStateProvider)
        {
            _httpClient = httpClient;
            _authStateProvider = authStateProvider;
        }

        // Get all events
        public async Task<List<EventDto>> GetAllEventsAsync()
        {
            try
            {
                LastErrorMessage = string.Empty;
                var response = await _httpClient.GetAsync("api/events");
                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadFromJsonAsync<List<EventDto>>() ?? new List<EventDto>();
                }

                LastErrorMessage = await ExtractErrorMessageAsync(response, "Failed to retrieve events from the registry.");
                return new List<EventDto>();
            }
            catch (Exception ex)
            {
                LastErrorMessage = $"Network or connection error: {ex.Message}";
                return new List<EventDto>();
            }
        }

        // Get event by ID
        public async Task<EventDto> GetEventByIdAsync(int id)
        {
            try
            {
                LastErrorMessage = string.Empty;
                var response = await _httpClient.GetAsync($"api/events/{id}");
                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadFromJsonAsync<EventDto>();
                }

                if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    LastErrorMessage = "Event mission not found.";
                    return null;
                }

                LastErrorMessage = await ExtractErrorMessageAsync(response, "Failed to fetch event details.");
                return null;
            }
            catch (Exception ex)
            {
                LastErrorMessage = $"Network error: {ex.Message}";
                return null;
            }
        }

        // Create a new event (admin only)
        public async Task<bool> CreateEventAsync(EventCreateDto createDto)
        {
            var result = await CreateEventWithResultAsync(createDto);
            LastErrorMessage = result.ErrorMessage;
            return result.Success;
        }

        public async Task<ApiResult<EventDto>> CreateEventWithResultAsync(EventCreateDto createDto)
        {
            try
            {
                LastErrorMessage = string.Empty;
                var response = await _httpClient.PostAsJsonAsync("api/events", createDto);
                if (response.IsSuccessStatusCode)
                {
                    var created = await response.Content.ReadFromJsonAsync<EventDto>();
                    return ApiResult<EventDto>.Ok(created);
                }

                var error = await ExtractErrorMessageAsync(response, "Failed to create donation event.");
                LastErrorMessage = error;
                return ApiResult<EventDto>.Fail(error, (int)response.StatusCode);
            }
            catch (Exception ex)
            {
                var error = $"Error creating event: {ex.Message}";
                LastErrorMessage = error;
                return ApiResult<EventDto>.Fail(error, 500);
            }
        }

        // Update an existing event (admin only)
        public async Task<bool> UpdateEventAsync(int id, EventUpdateDto updateDto)
        {
            try
            {
                LastErrorMessage = string.Empty;
                var response = await _httpClient.PutAsJsonAsync($"api/events/{id}", updateDto);
                if (response.IsSuccessStatusCode)
                {
                    return true;
                }

                LastErrorMessage = await ExtractErrorMessageAsync(response, "Failed to update event.");
                return false;
            }
            catch (Exception ex)
            {
                LastErrorMessage = $"Error updating event: {ex.Message}";
                return false;
            }
        }

        // Delete an event (admin only)
        public async Task<bool> DeleteEventAsync(int id)
        {
            try
            {
                LastErrorMessage = string.Empty;
                var response = await _httpClient.DeleteAsync($"api/events/{id}");
                if (response.IsSuccessStatusCode)
                {
                    return true;
                }

                LastErrorMessage = await ExtractErrorMessageAsync(response, "Failed to delete event.");
                return false;
            }
            catch (Exception ex)
            {
                LastErrorMessage = $"Error deleting event: {ex.Message}";
                return false;
            }
        }

        private static async Task<string> ExtractErrorMessageAsync(HttpResponseMessage response, string fallback)
        {
            try
            {
                var raw = await response.Content.ReadAsStringAsync();
                if (!string.IsNullOrWhiteSpace(raw))
                {
                    // Clean quotes if plain string returned by controller
                    return raw.Trim('"', ' ', '\r', '\n');
                }
            }
            catch { }
            return fallback;
        }
    }
}
