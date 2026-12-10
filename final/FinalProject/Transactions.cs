
namespace ThePurchaseCalculator;

public abstract class Transaction
{
    private DateTime _date;
    private decimal _amount;
    private string _category;
    private string _description;

    public DateTime Date => _date;
    public decimal Amount => _amount;
    public string Category => _category;
    public string Description => _description;

    protected Transaction(
        decimal amount,
        string category,
        string description)
    {
        if (amount <= 0)
        {
            throw new ArgumentException(
                "Amount must be greater than zero.");
        }

        _date = DateTime.Now;
        _amount = amount;
        _category = category;
        _description = description;
    }

    public abstract decimal GetSignedAmount();

    public abstract string GetTransactionType();

    public virtual string GetDetails()
    {
        return $"{Date:d} | {GetTransactionType()} | " +
               $"{Category} | {Description} | {Amount:C}";
    }
}
