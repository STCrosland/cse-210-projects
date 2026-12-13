namespace ThePurchaseCalculator;

public class Income : Transaction
{
    private string _source;

    public string Source => _source;

    public Income(decimal amount, string source, string description, DateTime? date = null)
        : base(amount, "Income", description, date)
    {
        _source = source;
    }

    public override decimal GetSignedAmount()
    {
        return Amount;
    }

    public override string GetTransactionType()
    {
        return "Income";
    }

    public void UpdateIncome(decimal amount, string source, string description, DateTime date)
    {
        UpdateDetails(amount, "Income", description, date);
        _source = source;
    }

    public override string GetDetails()
    {
        return $"{Date:MM/dd/yyyy} | Income | {Source} | {Description} | {Amount:C}";
    }
}