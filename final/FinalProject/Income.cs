
namespace ThePurchaseCalculator;

public class Income : Transaction
{
    private string _source;

    public string Source => _source;

    public Income(
        decimal amount,
        string source,
        string description)
        : base(amount, "Income", description)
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

    public override string GetDetails()
    {
        return base.GetDetails() + $" | Source: {Source}";
    }
}
