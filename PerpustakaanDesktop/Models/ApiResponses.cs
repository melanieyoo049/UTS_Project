using System.Text.Json.Serialization;

namespace PerpustakaanDesktop.Models;

public class BasicApiResponse
{
    [JsonPropertyName("success")]
    public bool Success { get; set; }

    [JsonPropertyName("message")]
    public string? Message { get; set; }

    [JsonIgnore]
    public int StatusCode { get; set; }
}

public class ApiResponse<T> : BasicApiResponse
{
    [JsonPropertyName("data")]
    public T? Data { get; set; }
}

public class LoginResponse : BasicApiResponse
{
    [JsonPropertyName("token")]
    public string? Token { get; set; }

    [JsonPropertyName("user")]
    public User? User { get; set; }
}
