namespace SmartParking.TerminalApi.Models.Requests;

public class TransactionHistoryRequest
{
    public string CardId { get; set; } = string.Empty;
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
