namespace SmartParking.TerminalApi.Models.Entities;

public class Card
{
    public string CardId { get; set; } = string.Empty;
    public string CardType { get; set; } = string.Empty;       // "Registered" or "Guest"
    public string Status { get; set; } = string.Empty;         // "Active", "Inactive", "Lost"
    public DateTime IssuedDate { get; set; }
    public Guid? LinkedUserId { get; set; }
    public DateTime? LinkedAt { get; set; }
    public decimal Balance { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
