namespace SmartParking.TerminalApi.Models.Responses;

public class ErrorResponse
{
    public bool Success { get; set; } = false;
    public string Error { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
}
