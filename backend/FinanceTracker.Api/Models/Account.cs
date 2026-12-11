namespace FinanceTracker.Api.Models;

public class Account
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string Name { get; set; } = string.Empty;
    public AccountType Type { get; set; }
    public string Currency { get; set; } = "ZAR";
    public decimal OpeningBalance { get; set; }

    public User User { get; set; } = null!;
    public List<Transaction> Transactions { get; set; } = new();
}