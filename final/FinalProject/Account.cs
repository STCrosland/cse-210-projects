
namespace ThePurchaseCalculator;

public class Account
{
    private string _ownerName;
    private decimal _startingBalance;

    public string OwnerName => _ownerName;
    public decimal StartingBalance => _startingBalance;

    public Account(string ownerName, decimal startingBalance)
    {
        _ownerName = ownerName;
        _startingBalance = startingBalance;
    }
}
