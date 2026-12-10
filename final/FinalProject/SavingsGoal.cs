
namespace ThePurchaseCalculator;

public class SavingsGoal
{
    private string _name;
    private decimal _targetAmount;
    private decimal _savedAmount;

    public string Name => _name;
    public decimal TargetAmount => _targetAmount;
    public decimal SavedAmount => _savedAmount;

    public SavingsGoal(string name, decimal targetAmount)
    {
        _name = name;
        _targetAmount = targetAmount;
        _savedAmount = 0;
    }

    public void AddSavings(decimal amount)
    {
        if (amount > 0)
        {
            _savedAmount += amount;
        }
    }

    public decimal GetRemainingAmount()
    {
        return Math.Max(0, TargetAmount - SavedAmount);
    }

    public decimal GetProgressPercentage()
    {
        if (TargetAmount <= 0)
        {
            return 0;
        }

        return Math.Min(100, SavedAmount / TargetAmount * 100);
    }
}
