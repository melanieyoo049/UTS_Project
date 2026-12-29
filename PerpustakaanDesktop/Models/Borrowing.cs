using System.Text.Json.Serialization;

namespace PerpustakaanDesktop.Models;

public class Borrowing
{
    public const int FinePerDay = 1000;

    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("user_id")]
    public int UserId { get; set; }

    [JsonPropertyName("book_id")]
    public int BookId { get; set; }

    [JsonPropertyName("borrow_date")]
    public string BorrowDate { get; set; } = string.Empty;

    [JsonPropertyName("due_date")]
    public string DueDate { get; set; } = string.Empty;

    [JsonPropertyName("return_date")]
    public string? ReturnDate { get; set; }

    [JsonPropertyName("status")]
    public string Status { get; set; } = string.Empty;

    [JsonPropertyName("notes")]
    public string? Notes { get; set; }

    [JsonPropertyName("user_name")]
    public string UserName { get; set; } = string.Empty;

    [JsonPropertyName("user_email")]
    public string UserEmail { get; set; } = string.Empty;

    [JsonPropertyName("book_title")]
    public string BookTitle { get; set; } = string.Empty;

    [JsonPropertyName("book_author")]
    public string BookAuthor { get; set; } = string.Empty;

    [JsonPropertyName("cover_url")]
    public string? CoverUrl { get; set; }

    [JsonIgnore]
    public int LateDays
    {
        get
        {
            if (!DateTime.TryParse(DueDate, out var due)) return 0;

            var referenceDate = !string.IsNullOrWhiteSpace(ReturnDate) &&
                                DateTime.TryParse(ReturnDate, out var returned)
                ? returned.Date
                : DateTime.Today;

            var diff = (referenceDate - due.Date).Days;
            return diff > 0 ? diff : 0;
        }
    }

    [JsonIgnore]
    public int FineAmount => LateDays * FinePerDay;

    [JsonIgnore]
    public string FineText => FineAmount > 0 ? $"Rp {FineAmount:N0}" : "-";

    [JsonIgnore]
    public bool IsReturned => string.Equals(Status, "returned", StringComparison.OrdinalIgnoreCase);

    [JsonIgnore]
    public string StatusText => IsReturned ? "Dikembalikan" : (LateDays > 0 ? "Terlambat" : "Dipinjam");
}
