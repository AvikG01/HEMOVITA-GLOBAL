// File: BloodDonationClient/Services/EventReportService.cs

using BloodDonationClient.Models;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace BloodDonationClient.Services
{
    public class EventReportService
    {
        private readonly HttpClient _httpClient;

        public string LastErrorMessage { get; private set; } = string.Empty;

        public EventReportService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        // Get all event reports
        public async Task<List<EventReportDto>> GetAllEventReportsAsync()
        {
            try
            {
                LastErrorMessage = string.Empty;
                var response = await _httpClient.GetAsync("api/EventReports");
                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadFromJsonAsync<List<EventReportDto>>() ?? new List<EventReportDto>();
                }

                LastErrorMessage = "Failed to fetch event reports.";
                return new List<EventReportDto>();
            }
            catch (Exception ex)
            {
                LastErrorMessage = $"Network error: {ex.Message}";
                return new List<EventReportDto>();
            }
        }

        // Get a specific event report by EventId
        public async Task<EventReportDto> GetEventReportByEventIdAsync(int eventId)
        {
            try
            {
                LastErrorMessage = string.Empty;
                var response = await _httpClient.GetAsync($"api/EventReports/{eventId}");
                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadFromJsonAsync<EventReportDto>();
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    return null;
                }

                LastErrorMessage = "Failed to fetch the event report.";
                return null;
            }
            catch (Exception ex)
            {
                LastErrorMessage = $"Network error: {ex.Message}";
                return null;
            }
        }

        // Create a new event report
        public async Task<bool> CreateEventReportAsync(EventReportCreateDto createDto)
        {
            try
            {
                LastErrorMessage = string.Empty;
                var response = await _httpClient.PostAsJsonAsync("api/EventReports", createDto);
                if (response.IsSuccessStatusCode)
                {
                    return true;
                }

                var raw = await response.Content.ReadAsStringAsync();
                LastErrorMessage = !string.IsNullOrWhiteSpace(raw) 
                    ? raw.Trim('"', ' ', '\r', '\n') 
                    : "Failed to create event report.";
                return false;
            }
            catch (Exception ex)
            {
                LastErrorMessage = $"Network error: {ex.Message}";
                return false;
            }
        }

        // Update an existing event report
        public async Task<bool> UpdateEventReportAsync(int eventId, EventReportUpdateDto updateDto)
        {
            try
            {
                LastErrorMessage = string.Empty;
                var response = await _httpClient.PutAsJsonAsync($"api/EventReports/{eventId}", updateDto);
                if (response.IsSuccessStatusCode)
                {
                    return true;
                }

                var raw = await response.Content.ReadAsStringAsync();
                LastErrorMessage = !string.IsNullOrWhiteSpace(raw)
                    ? raw.Trim('"', ' ', '\r', '\n')
                    : "Failed to update event report.";
                return false;
            }
            catch (Exception ex)
            {
                LastErrorMessage = $"Network error: {ex.Message}";
                return false;
            }
        }

        // Delete an event report
        public async Task<bool> DeleteEventReportAsync(int eventId)
        {
            try
            {
                LastErrorMessage = string.Empty;
                var response = await _httpClient.DeleteAsync($"api/EventReports/{eventId}");
                if (response.IsSuccessStatusCode)
                {
                    return true;
                }

                LastErrorMessage = await response.Content.ReadAsStringAsync();
                return false;
            }
            catch (Exception ex)
            {
                LastErrorMessage = $"Network error: {ex.Message}";
                return false;
            }
        }

        // Get event summary (aggregate statistics for dashboard/home)
        public async Task<EventSummaryDto> GetEventSummaryAsync()
        {
            try
            {
                LastErrorMessage = string.Empty;
                var response = await _httpClient.GetAsync("api/EventReports/summary");
                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadFromJsonAsync<EventSummaryDto>();
                }

                LastErrorMessage = "Failed to fetch event telemetry summary.";
                return new EventSummaryDto();
            }
            catch (Exception ex)
            {
                LastErrorMessage = $"Network error: {ex.Message}";
                return new EventSummaryDto();
            }
        }
    }
}
