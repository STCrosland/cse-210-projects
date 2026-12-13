
namespace ThePurchaseCalculator;

public class Program
{
    private static FinanceManager _financeManager;

    public static void Main(string[] args)
    {
        _financeManager = new FinanceManager(new Account("User", 0));

        bool running = true;

        while (running)
        {
            DisplayMenu();

            Console.Write("Select an option: ");
            string choice = Console.ReadLine() ?? "";

            switch (choice)
            {
                case "1":
                    _financeManager.DisplayFinancialSummary();
                    break;
                case "2":
                    AddIncome();
                    break;
                case "3":
                    AddExpense();
                    break;
                case "4":
                    _financeManager.DisplayTransactions();
                    break;
                case "5":
                    CreateBudget();
                    break;
                case "6":
                    _financeManager.DisplayBudgets();
                    break;
                case "7":
                    CreateSavingsGoal();
                    break;
                case "8":
                    AddSavings();
                    break;
                case "9":
                    _financeManager.DisplaySavingsGoals();
                    break;
                case "10":
                    _financeManager.DisplayCategories();
                    break;
                case "11":
                    AddCategory();
                    break;
                case "12":
                    DeleteTransaction();
                    break;
                case "13":
                    _financeManager.DisplayMonthlyReport();
                    break;
                case "14":
                    UpdateAccount();
                    break;
                case "0":
                    _financeManager.SaveData();
                    running = false;
                    Console.WriteLine("Your financial information has been saved. Goodbye!");
                    break;
                default:
                    Console.WriteLine("Invalid selection. Please try again.");
                    break;
            }

            if (running)
            {
                Console.WriteLine("\nPress Enter to continue.");
                Console.ReadLine();
            }
        }
    }

    private static void DisplayMenu()
    {
        Console.Clear();

        Console.WriteLine("==================================");
        Console.WriteLine("       THE PURCHASE CALCULATOR");
        Console.WriteLine("==================================");
        Console.WriteLine("1. View Financial Summary");
        Console.WriteLine("2. Add Income");
        Console.WriteLine("3. Add Expense");
        Console.WriteLine("4. View Transaction History");
        Console.WriteLine("5. Create Budget");
        Console.WriteLine("6. View Budgets");
        Console.WriteLine("7. Create Savings Goal");
        Console.WriteLine("8. Add Savings");
        Console.WriteLine("9. View Savings Goals");
        Console.WriteLine("10. View Categories");
        Console.WriteLine("11. Add Expense Category");
        Console.WriteLine("12. Delete Transaction");
        Console.WriteLine("13. View Monthly Report");
        Console.WriteLine("14. Update Account");
        Console.WriteLine("0. Save and Exit");
        Console.WriteLine("==================================");
    }

    private static void AddIncome()
    {
        Console.WriteLine("\n========== ADD INCOME ==========");

        decimal amount = GetDecimal("Enter income amount: ");

        Console.Write("Enter income source: ");
        string source = Console.ReadLine() ?? "";

        Console.Write("Enter description: ");
        string description = Console.ReadLine() ?? "";

        _financeManager.AddTransaction(new Income(amount, source, description));

        Console.WriteLine("Income successfully added.");
    }

    private static void AddExpense()
    {
        Console.WriteLine("\n========== ADD EXPENSE ==========");

        _financeManager.DisplayCategories();

        Console.Write("Enter expense category: ");
        string category = Console.ReadLine() ?? "";

        decimal amount = GetDecimal("Enter expense amount: ");

        Console.Write("Enter description: ");
        string description = Console.ReadLine() ?? "";

        _financeManager.AddTransaction(new Expense(amount, category, description));

        Console.WriteLine("Expense successfully added.");
    }

    private static void CreateBudget()
    {
        Console.WriteLine("\n========== CREATE BUDGET ==========");

        _financeManager.DisplayCategories();

        Console.Write("Enter budget category: ");
        string category = Console.ReadLine() ?? "";

        decimal limit = GetDecimal("Enter monthly budget limit: ");

        _financeManager.AddBudget(category, limit);

        Console.WriteLine("Budget successfully saved.");
    }

    private static void CreateSavingsGoal()
    {
        Console.WriteLine("\n========== CREATE SAVINGS GOAL ==========");

        Console.Write("Enter savings goal name: ");
        string name = Console.ReadLine() ?? "";

        decimal target = GetDecimal("Enter target amount: ");

        _financeManager.AddSavingsGoal(name, target);

        Console.WriteLine("Savings goal successfully created.");
    }

    private static void AddSavings()
    {
        Console.WriteLine("\n========== ADD SAVINGS ==========");

        _financeManager.DisplaySavingsGoals();

        if (_financeManager.SavingsGoals.Count == 0)
        {
            return;
        }

        int index = GetInteger("Enter the number of the savings goal: ") - 1;

        if (index < 0 || index >= _financeManager.SavingsGoals.Count)
        {
            Console.WriteLine("Invalid savings goal selection.");
            return;
        }

        decimal amount = GetDecimal("Enter amount to add: ");

        _financeManager.AddSavings(index, amount);
    }

    private static void AddCategory()
    {
        Console.WriteLine("\n========== ADD CATEGORY ==========");

        Console.Write("Enter the new category name: ");
        string name = Console.ReadLine() ?? "";

        if (string.IsNullOrWhiteSpace(name))
        {
            Console.WriteLine("Category name cannot be empty.");
            return;
        }

        _financeManager.AddCategory(name);
    }

    private static void DeleteTransaction()
    {
        Console.WriteLine("\n========== DELETE TRANSACTION ==========");

        _financeManager.DisplayTransactions();

        if (_financeManager.Transactions.Count == 0)
        {
            return;
        }

        int index = GetInteger("Enter the transaction number to delete: ") - 1;

        if (index < 0 || index >= _financeManager.Transactions.Count)
        {
            Console.WriteLine("Invalid transaction selection.");
            return;
        }

        _financeManager.DeleteTransaction(index);

        Console.WriteLine("Transaction successfully deleted.");
    }

    private static void UpdateAccount()
    {
        Console.WriteLine("\n========== UPDATE ACCOUNT ==========");

        Console.Write($"Enter account owner's name ({_financeManager.Account.OwnerName}): ");
        string name = Console.ReadLine() ?? "";

        if (string.IsNullOrWhiteSpace(name))
        {
            name = _financeManager.Account.OwnerName;
        }

        Console.Write($"Enter starting balance ({_financeManager.Account.StartingBalance:C}): ");
        string balanceInput = Console.ReadLine() ?? "";

        decimal balance = _financeManager.Account.StartingBalance;

        if (!string.IsNullOrWhiteSpace(balanceInput) &&
            (!decimal.TryParse(balanceInput, out balance) || balance < 0))
        {
            Console.WriteLine("Please enter a valid nonnegative balance.");
            return;
        }

        _financeManager.UpdateAccount(name, balance);

        Console.WriteLine("Account successfully updated.");
    }

    private static decimal GetDecimal(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);

            if (decimal.TryParse(Console.ReadLine(), out decimal value) && value > 0)
            {
                return value;
            }

            Console.WriteLine("Please enter an amount greater than zero.");
        }
    }

    private static int GetInteger(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);

            if (int.TryParse(Console.ReadLine(), out int value))
            {
                return value;
            }

            Console.WriteLine("Please enter a valid whole number.");
        }
    }
}
