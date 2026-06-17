namespace SmartParking.TerminalApi.Models.Responses;

public class ExitResponse
{
    public bool Success { get; set; }
    public bool ExitAuthorized { get; set; }
    public string SessionId { get; set; } = string.Empty;
    public string CardId { get; set; } = string.Empty;
    public string? EntryDateTime { get; set; }
    public string? ExitDateTime { get; set; }
    public int? DurationMinutes { get; set; }
    public decimal? FeeAmount { get; set; }
    public string? PaymentStatus { get; set; }
    public string? ModeOfPayment { get; set; }
    public string Message { get; set; } = string.Empty;
    public string? Error { get; set; }
}
