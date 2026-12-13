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

    protected Transaction(decimal amount, string category, string description, DateTime? date = null)
    {
        if (amount <= 0)
        {
            throw new ArgumentException("Amount must be greater than zero.");
        }

        _date = date ?? DateTime.Today;
        _amount = amount;
        _category = category;
        _description = description;
    }

    protected void UpdateDetails(decimal amount, string category, string description, DateTime date)
    {
        if (amount <= 0)
        {
            throw new ArgumentException("Amount must be greater than zero.");
        }

        _amount = amount;
        _category = category;
        _description = description;
        _date = date;
    }

    public abstract decimal GetSignedAmount();

    public abstract string GetTransactionType();

    public virtual string GetDetails()
    {
        return $"{Date:MM/dd/yyyy} | {GetTransactionType()} | {Category} | {Description} | {Amount:C}";
    }
}