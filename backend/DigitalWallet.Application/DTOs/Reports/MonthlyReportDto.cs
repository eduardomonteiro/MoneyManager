namespace DigitalWallet.Application.DTOs.Reports;

public class MonthlyReportDto
{
    public int Year { get; set; }
    public int Month { get; set; }
    public string PrimaryCurrency { get; set; } = string.Empty;
    public decimal TotalIncome { get; set; }
    public decimal TotalExpenses { get; set; }
    public decimal TotalInvestments { get; set; }
    public decimal Remaining { get; set; }
    public List<TransactionSummaryDto> TopExpenses { get; set; } = new();
}

public class TransactionSummaryDto
{
    public string Name { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Currency { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
}

public class FutureMonthDto
{
    public int Year { get; set; }
    public int Month { get; set; }
    public List<InstallmentPreviewDto> ActiveInstallments { get; set; } = new();
}

public class InstallmentPreviewDto
{
    public string Name { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Currency { get; set; } = string.Empty;
    public int CurrentInstallment { get; set; }
    public int TotalInstallments { get; set; }
}
