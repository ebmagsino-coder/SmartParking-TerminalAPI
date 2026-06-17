namespace SmartParking.TerminalApi.Models.Requests;

public class ExitRequest
{
    public string CardId { get; set; } = string.Empty;
    public string SessionId { get; set; } = string.Empty;       // 7-digit sequence
    public string ExitDate { get; set; } = string.Empty;        // MM/DD/YYYY
    public string ExitTime { get; set; } = string.Empty;        // HH:mm:ss
    public string ModeOfPayment { get; set; } = string.Empty;   // CASH or PREPAID
}
