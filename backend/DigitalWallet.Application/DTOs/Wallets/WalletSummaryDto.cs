namespace DigitalWallet.Application.DTOs.Wallets;

public class WalletSummaryDto
{
    public string PrimaryCurrency { get; set; } = string.Empty;
    public decimal TotalIncomeConverted { get; set; }
    public decimal TotalExpensesConverted { get; set; }
    public decimal TotalInvestmentsConverted { get; set; }
    public decimal NetBalanceConverted { get; set; }
    public List<MiniWalletDto> MiniWallets { get; set; } = new();
}
