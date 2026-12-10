
namespace ThePurchaseCalculator;

public class Expense : Transaction
{
    public Expense(
        decimal amount,
        string category,
        string description)
        : base(amount, category, description)
    {
    }

    public override decimal GetSignedAmount()
    {
        return -Amount;
    }

    public override string GetTransactionType()
    {
        return "Expense";
    }
}
