namespace SmartParking.TerminalApi.Models.Responses;

public class LoadBalanceResponse
{
    public bool Success { get; set; }
    public string CardId { get; set; } = string.Empty;
    public string TransactionId { get; set; } = string.Empty;
    public decimal LoadAmount { get; set; }
    public decimal PreviousBalance { get; set; }
    public decimal NewBalance { get; set; }
    public string ModeOfPayment { get; set; } = string.Empty;
    public string Timestamp { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string? Error { get; set; }
}
