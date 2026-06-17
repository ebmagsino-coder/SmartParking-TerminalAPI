namespace SmartParking.TerminalApi.Models.Responses;

public class SessionResponse
{
    public string SessionId { get; set; } = string.Empty;
    public string CardId { get; set; } = string.Empty;
    public string? EntryDateTime { get; set; }
    public string? ExitDateTime { get; set; }
    public int? DurationMinutes { get; set; }
    public decimal? FeeAmount { get; set; }
    public string Status { get; set; } = string.Empty;
    public string PaymentStatus { get; set; } = string.Empty;
}
