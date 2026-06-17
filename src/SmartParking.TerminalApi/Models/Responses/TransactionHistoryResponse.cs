namespace SmartParking.TerminalApi.Models.Responses;

public class TransactionHistoryResponse
{
    public bool Success { get; set; }
    public string CardId { get; set; } = string.Empty;
    public int TotalRecords { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public List<TransactionRecord> Transactions { get; set; } = new();
    public string? Error { get; set; }
    public string? Message { get; set; }
}

public class TransactionRecord
{
    public string TransactionId { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;           // "PARKING" or "LOAD"
    public string? SessionId { get; set; }
    public decimal Amount { get; set; }
    public string? ModeOfPayment { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? EntryDateTime { get; set; }
    public string? ExitDateTime { get; set; }
    public int? DurationMinutes { get; set; }
    public string Timestamp { get; set; } = string.Empty;
}
