namespace SmartParking.TerminalApi.Models.Requests;

public class LoadBalanceRequest
{
    public string CardId { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string ModeOfPayment { get; set; } = string.Empty;   // CASH
}
