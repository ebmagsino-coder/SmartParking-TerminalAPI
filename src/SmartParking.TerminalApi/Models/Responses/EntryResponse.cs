namespace SmartParking.TerminalApi.Models.Responses;

public class EntryResponse
{
    public bool Success { get; set; }
    public string SessionId { get; set; } = string.Empty;
    public string CardId { get; set; } = string.Empty;
    public string EntryDateTime { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
}
