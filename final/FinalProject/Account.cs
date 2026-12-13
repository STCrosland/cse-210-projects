namespace ThePurchaseCalculator;

public class Account
{
    private string _ownerName;
    private decimal _startingBalance;

    public string OwnerName => _ownerName;
    public decimal StartingBalance => _startingBalance;

    public Account(string ownerName, decimal startingBalance)
    {
        if (startingBalance < 0)
        {
            throw new ArgumentException("Starting balance cannot be negative.");
        }

        _ownerName = ownerName;
        _startingBalance = startingBalance;
    }

    public void UpdateAccount(string ownerName, decimal startingBalance)
    {
        if (startingBalance < 0)
        {
            throw new ArgumentException("Starting balance cannot be negative.");
        }

        _ownerName = ownerName;
        _startingBalance = startingBalance;
    }
}
