namespace DigitalWallet.Application.DTOs.Income;

public class IncomeDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Currency { get; set; } = string.Empty;
    public bool IsRecurring { get; set; }
    public int? DayOfMonth { get; set; }
    public DateTime CreatedAt { get; set; }
}
