
namespace ThePurchaseCalculator;

public class SavingsGoal
{
    private string _name;
    private decimal _targetAmount;
    private decimal _savedAmount;

    public string Name => _name;
    public decimal TargetAmount => _targetAmount;
    public decimal SavedAmount => _savedAmount;

    public SavingsGoal(string name, decimal targetAmount, decimal savedAmount = 0)
    {
        if (targetAmount <= 0)
        {
            throw new ArgumentException("Target amount must be greater than zero.");
        }

        if (savedAmount < 0)
        {
            throw new ArgumentException("Saved amount cannot be negative.");
        }

        _name = name;
        _targetAmount = targetAmount;
        _savedAmount = savedAmount;
    }

    public void AddSavings(decimal amount)
    {
        if (amount <= 0)
        {
            throw new ArgumentException("Savings amount must be greater than zero.");
        }

        _savedAmount += amount;
    }

    public void UpdateGoal(string name, decimal targetAmount)
    {
        if (targetAmount <= 0)
        {
            throw new ArgumentException("Target amount must be greater than zero.");
        }

        _name = name;
        _targetAmount = targetAmount;
    }

    public decimal GetRemainingAmount()
    {
        return Math.Max(0, TargetAmount - SavedAmount);
    }

    public decimal GetProgressPercentage()
    {
        return Math.Min(100, SavedAmount / TargetAmount * 100);
    }
}
