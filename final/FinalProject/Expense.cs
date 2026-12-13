namespace ThePurchaseCalculator;

public class Expense : Transaction
{
    public Expense(decimal amount, string category, string description, DateTime? date = null)
        : base(amount, category, description, date)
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

    public void UpdateExpense(decimal amount, string category, string description, DateTime date)
    {
        UpdateDetails(amount, category, description, date);
    }
}