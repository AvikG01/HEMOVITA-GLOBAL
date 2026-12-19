// File: BloodDonationClient/Services/AdminService.cs

using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using BloodDonationClient.Models;

namespace BloodDonationClient.Services
{
    public class AdminService
    {
        private readonly HttpClient _httpClient;
        public string LastErrorMessage { get; private set; } = string.Empty;

        public AdminService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        // Get all users
        public async Task<List<AdminUserDto>> GetAllUsersAsync()
        {
            try
            {
                LastErrorMessage = string.Empty;
                var response = await _httpClient.GetAsync("api/admin/users");
                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadFromJsonAsync<List<AdminUserDto>>() ?? new List<AdminUserDto>();
                }
                LastErrorMessage = "Failed to fetch user directory.";
                return new List<AdminUserDto>();
            }
            catch (Exception ex)
            {
                LastErrorMessage = $"Error: {ex.Message}";
                return new List<AdminUserDto>();
            }
        }

        // Get user by ID
        public async Task<AdminUserDto> GetUserByIdAsync(int id)
        {
            try
            {
                LastErrorMessage = string.Empty;
                var response = await _httpClient.GetAsync($"api/admin/users/{id}");
                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadFromJsonAsync<AdminUserDto>();
                }
                LastErrorMessage = "User profile not found.";
                return null;
            }
            catch (Exception ex)
            {
                LastErrorMessage = $"Error: {ex.Message}";
                return null;
            }
        }

        // Update user
        public async Task<bool> UpdateUserAsync(int id, UpdateUserDto updateUserDto)
        {
            try
            {
                LastErrorMessage = string.Empty;
                var response = await _httpClient.PutAsJsonAsync($"api/admin/users/{id}", updateUserDto);
                if (response.IsSuccessStatusCode)
                {
                    return true;
                }
                LastErrorMessage = await response.Content.ReadAsStringAsync();
                return false;
            }
            catch (Exception ex)
            {
                LastErrorMessage = $"Error: {ex.Message}";
                return false;
            }
        }

        // Delete user
        public async Task<bool> DeleteUserAsync(int id)
        {
            try
            {
                LastErrorMessage = string.Empty;
                var response = await _httpClient.DeleteAsync($"api/admin/users/{id}");
                if (response.IsSuccessStatusCode)
                {
                    return true;
                }
                LastErrorMessage = await response.Content.ReadAsStringAsync();
                return false;
            }
            catch (Exception ex)
            {
                LastErrorMessage = $"Error: {ex.Message}";
                return false;
            }
        }
    }
}
