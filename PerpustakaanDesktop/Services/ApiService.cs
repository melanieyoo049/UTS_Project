using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using PerpustakaanDesktop.Models;

namespace PerpustakaanDesktop.Services;

/// <summary>
/// HTTP Client terpusat untuk berkomunikasi dengan REST API base_server.
/// Tidak ada query SQL langsung di sisi desktop.
/// </summary>
public class ApiService
{
    private static readonly HttpClient SharedHttpClient = new()
    {
        Timeout = TimeSpan.FromSeconds(15)
    };

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public string BaseUrl { get; }
    public string? Token { get; private set; }
    public User? CurrentUser { get; private set; }
    public bool IsAuthenticated => !string.IsNullOrWhiteSpace(Token) && CurrentUser != null;
    public bool IsAdmin => IsAuthenticated && CurrentUser!.IsAdmin;

    public ApiService(string? baseUrl = null)
    {
        var configured = baseUrl
            ?? Environment.GetEnvironmentVariable("DESKTOP_API_URL")
            ?? "http://localhost:3000/api";

        BaseUrl = configured.TrimEnd('/');
    }

    public void SetSession(string token, User user)
    {
        Token = token;
        CurrentUser = user;
    }

    public void ClearSession()
    {
        Token = null;
        CurrentUser = null;
    }

    // --- Autentikasi ---

    public async Task<LoginResponse> LoginAsync(string identifier, string password)
    {
        var body = new { identifier, password };
        var result = await SendJsonAsync<LoginResponse>(HttpMethod.Post, "/auth/login", body, includeAuth: false);

        if (result.Success && !string.IsNullOrWhiteSpace(result.Token) && result.User != null)
        {
            SetSession(result.Token, result.User);
        }

        return result;
    }

    public Task<ApiResponse<User>> GetProfileAsync()
    {
        return SendJsonAsync<ApiResponse<User>>(HttpMethod.Get, "/auth/me", includeAuth: true);
    }

    public Task<ApiResponse<List<User>>> GetUsersAsync()
    {
        return SendJsonAsync<ApiResponse<List<User>>>(HttpMethod.Get, "/auth/users", includeAuth: true);
    }

    // --- Katalog Buku ---

    public Task<ApiResponse<List<string>>> GetCategoriesAsync()
    {
        return SendJsonAsync<ApiResponse<List<string>>>(HttpMethod.Get, "/books/categories", includeAuth: false);
    }

    public Task<ApiResponse<List<Book>>> GetBooksAsync(string search = "", string category = "")
    {
        var queryParams = new List<string>();

        if (!string.IsNullOrWhiteSpace(search))
        {
            queryParams.Add($"search={Uri.EscapeDataString(search.Trim())}");
        }

        if (!string.IsNullOrWhiteSpace(category))
        {
            queryParams.Add($"category={Uri.EscapeDataString(category.Trim())}");
        }

        var path = queryParams.Count > 0
            ? $"/books?{string.Join("&", queryParams)}"
            : "/books";

        return SendJsonAsync<ApiResponse<List<Book>>>(HttpMethod.Get, path, includeAuth: false);
    }

    public Task<ApiResponse<Book>> GetBookByIdAsync(int id)
    {
        return SendJsonAsync<ApiResponse<Book>>(HttpMethod.Get, $"/books/{id}", includeAuth: false);
    }

    // --- CRUD Buku (Khusus Admin) ---

    public Task<ApiResponse<Book>> CreateBookAsync(BookPayload payload)
    {
        return SendJsonAsync<ApiResponse<Book>>(HttpMethod.Post, "/books", payload, includeAuth: true);
    }

    public Task<ApiResponse<Book>> UpdateBookAsync(int id, BookPayload payload)
    {
        return SendJsonAsync<ApiResponse<Book>>(HttpMethod.Put, $"/books/{id}", payload, includeAuth: true);
    }

    public Task<BasicApiResponse> DeleteBookAsync(int id)
    {
        return SendJsonAsync<BasicApiResponse>(HttpMethod.Delete, $"/books/{id}", includeAuth: true);
    }

    // --- Transaksi Peminjaman (Khusus Admin) ---

    public Task<ApiResponse<List<Borrowing>>> GetAllBorrowingsAsync()
    {
        return SendJsonAsync<ApiResponse<List<Borrowing>>>(HttpMethod.Get, "/borrowings", includeAuth: true);
    }

    public Task<BasicApiResponse> ReturnBookAsync(int borrowId)
    {
        return SendJsonAsync<BasicApiResponse>(HttpMethod.Put, $"/borrowings/{borrowId}/return", includeAuth: true);
    }

    // --- Helper HTTP ---

    private async Task<T> SendJsonAsync<T>(
        HttpMethod method,
        string path,
        object? body = null,
        bool includeAuth = false) where T : BasicApiResponse, new()
    {
        var url = $"{BaseUrl}{path}";

        using var request = new HttpRequestMessage(method, url);
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

        if (includeAuth && !string.IsNullOrWhiteSpace(Token))
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", Token);
        }

        if (body != null)
        {
            var json = JsonSerializer.Serialize(body, JsonOptions);
            request.Content = new StringContent(json, Encoding.UTF8, "application/json");
        }

        try
        {
            using var response = await SharedHttpClient.SendAsync(request);
            var statusCode = (int)response.StatusCode;
            var responseText = await response.Content.ReadAsStringAsync();

            if (string.IsNullOrWhiteSpace(responseText))
            {
                return new T
                {
                    Success = response.IsSuccessStatusCode,
                    StatusCode = statusCode,
                    Message = response.IsSuccessStatusCode
                        ? "Permintaan berhasil."
                        : $"Server mengembalikan status {statusCode}."
                };
            }

            var parsed = JsonSerializer.Deserialize<T>(responseText, JsonOptions);
            if (parsed == null)
            {
                return new T
                {
                    Success = false,
                    StatusCode = statusCode,
                    Message = "Format respons server tidak dapat dibaca."
                };
            }

            parsed.StatusCode = statusCode;
            return parsed;
        }
        catch (TaskCanceledException)
        {
            return new T
            {
                Success = false,
                StatusCode = 0,
                Message = "Koneksi ke server timeout. Pastikan backend base_server sedang berjalan."
            };
        }
        catch (HttpRequestException)
        {
            return new T
            {
                Success = false,
                StatusCode = 0,
                Message = $"Tidak dapat terhubung ke server ({BaseUrl}). Pastikan backend aktif."
            };
        }
        catch (JsonException)
        {
            return new T
            {
                Success = false,
                StatusCode = 0,
                Message = "Respons dari server bukan JSON yang valid."
            };
        }
    }
}
