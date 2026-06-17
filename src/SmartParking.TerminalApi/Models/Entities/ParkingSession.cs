namespace SmartParking.TerminalApi.Models.Entities;

public class ParkingSession
{
    public string SessionId { get; set; } = string.Empty;      // Format: P + YYYYMMDD + 7-digit seq
    public string CardId { get; set; } = string.Empty;
    public string EntryDate { get; set; } = string.Empty;      // Raw from terminal: MM/DD/YYYY
    public string EntryTime { get; set; } = string.Empty;      // Raw from terminal: HH:mm:ss
    public DateTime EntryDateTime { get; set; }                 // Parsed datetime for queries
    public string? ExitDate { get; set; }                       // Raw from terminal: MM/DD/YYYY
    public string? ExitTime { get; set; }                       // Raw from terminal: HH:mm:ss
    public DateTime? ExitDateTime { get; set; }                 // Parsed datetime for queries
    public int? DurationMinutes { get; set; }                   // Calculated at exit
    public decimal? FeeAmount { get; set; }                     // Calculated at exit
    public string Status { get; set; } = "Active";             // Active/Completed/Cancelled
    public string? ModeOfPayment { get; set; }                  // CASH or PREPAID
    public string PaymentStatus { get; set; } = "Pending";     // Pending/Paid
    public DateTime? PaidAt { get; set; }
    public DateTime? GracePeriodExpiry { get; set; }            // PaidAt + 15 min (for PREPAID)
    public byte[] RowVersion { get; set; } = Array.Empty<byte>(); // Optimistic concurrency
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
