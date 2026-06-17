namespace SmartParking.TerminalApi.Models.Entities;

public class RateConfiguration
{
    public int Id { get; set; }
    public int FreeMinutes { get; set; }
    public decimal HourlyRate { get; set; }
    public decimal DailyMaximum { get; set; }
    public decimal LostCardPenalty { get; set; }
    public int GracePeriodMinutes { get; set; }
    public DateTime EffectiveFrom { get; set; }
    public bool IsActive { get; set; }
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
