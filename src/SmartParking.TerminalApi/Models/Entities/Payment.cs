namespace SmartParking.TerminalApi.Models.Entities;

public class Payment
{
    public Guid TransactionId { get; set; }
    public string SessionId { get; set; } = string.Empty;
    public string CardId { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string ModeOfPayment { get; set; } = string.Empty;  // CASH, PREPAID, or LOAD
    public string Status { get; set; } = "Pending";            // Pending/Paid/Failed
    public DateTime? PaidAt { get; set; }
    public DateTime CreatedAt { get; set; }
}
