namespace SmartParking.TerminalApi.Models.Responses;

public class BalanceInquiryResponse
{
    public bool Success { get; set; }
    public string CardId { get; set; } = string.Empty;
    public string CardType { get; set; } = string.Empty;
    public decimal Balance { get; set; }
    public string Message { get; set; } = string.Empty;
    public string? Error { get; set; }
}
