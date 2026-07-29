using System.Text.Json.Serialization;

namespace WebApi.Responses
{
    public sealed record ApiResponse<T>
    {
        public required bool Success { get; init; }

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public T? Data { get; init; }

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? Message { get; init; }

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public IReadOnlyList<string>? Errors { get; init; }
    }

    public static class ApiResponse
    {
        public static ApiResponse<T> Ok<T>(T? data, string? message = null) => new()
        {
            Success = true,
            Data = data,
            Message = message
        };

        public static ApiResponse<T> Fail<T>(string message, IReadOnlyList<string>? errors = null) => new()
        {
            Success = false,
            Message = message,
            Errors = errors
        };
    }
}
