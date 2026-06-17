namespace SmartParking.TerminalApi.Models.Responses;

public class CardValidationResponse
{
    public bool Valid { get; set; }
    public string CardId { get; set; } = string.Empty;
    public string CardType { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public bool HasActiveSession { get; set; }
}
