// File: BloodDonationClient/Models/ApiResult.cs

using System;

namespace BloodDonationClient.Models
{
    public class ApiResult
    {
        public bool Success { get; set; }
        public string ErrorMessage { get; set; } = string.Empty;
        public int StatusCode { get; set; } = 200;

        public static ApiResult Ok() => new ApiResult { Success = true, StatusCode = 200 };
        public static ApiResult Fail(string message, int statusCode = 400) => 
            new ApiResult { Success = false, ErrorMessage = message, StatusCode = statusCode };
    }

    public class ApiResult<T>
    {
        public bool Success { get; set; }
        public T Data { get; set; }
        public string ErrorMessage { get; set; } = string.Empty;
        public int StatusCode { get; set; } = 200;

        public static ApiResult<T> Ok(T data) => 
            new ApiResult<T> { Success = true, Data = data, StatusCode = 200 };

        public static ApiResult<T> Fail(string message, int statusCode = 400) => 
            new ApiResult<T> { Success = false, ErrorMessage = message, StatusCode = statusCode, Data = default };
    }
}
