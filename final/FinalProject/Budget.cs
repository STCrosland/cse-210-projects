namespace ThePurchaseCalculator;

public class Budget
{
    private string _category;
    private decimal _monthlyLimit;

    public string Category => _category;
    public decimal MonthlyLimit => _monthlyLimit;

    public Budget(string category, decimal monthlyLimit)
    {
        if (monthlyLimit <= 0)
        {
            throw new ArgumentException("Budget must be greater than zero.");
        }

        _category = category;
        _monthlyLimit = monthlyLimit;
    }

    public void UpdateLimit(decimal monthlyLimit)
    {
        if (monthlyLimit <= 0)
        {
            throw new ArgumentException("Budget must be greater than zero.");
        }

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

        return $"{remaining:C} remaining";
    }
}