namespace SmartParking.TerminalApi.Models.Requests;

public class EntryRequest
{
    public string CardId { get; set; } = string.Empty;
    public string SessionId { get; set; } = string.Empty;    // 7-digit sequence
    public string EntryDate { get; set; } = string.Empty;    // MM/DD/YYYY
    public string EntryTime { get; set; } = string.Empty;    // HH:mm:ss
}
