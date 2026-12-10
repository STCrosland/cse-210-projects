
namespace ThePurchaseCalculator;

public class Budget
{
    private string _categoryName;
    private decimal _monthlyLimit;

    public string CategoryName => _categoryName;
    public decimal MonthlyLimit => _monthlyLimit;

    public Budget(string categoryName, decimal monthlyLimit)
    {
        _categoryName = categoryName;
        _monthlyLimit = monthlyLimit;
    }

    public decimal GetRemainingAmount(decimal amountSpent)
    {
        return MonthlyLimit - amountSpent;
    }

    public string GetStatus(decimal amountSpent)
    {
        decimal remaining = GetRemainingAmount(amountSpent);

        if (remaining < 0)
        {
            return $"Over budget by {-remaining:C}";
        }

        return $"Remaining: {remaining:C}";
    }
}
