
namespace ThePurchaseCalculator;

public class FinanceManager
{
    private Account _account;

    private List<Transaction> _transactions;
    private List<Category> _categories;
    private List<Budget> _budgets;
    private List<SavingsGoal> _savingsGoals;

    public IReadOnlyList<Transaction> Transactions => _transactions;
    public IReadOnlyList<Category> Categories => _categories;
    public IReadOnlyList<Budget> Budgets => _budgets;
    public IReadOnlyList<SavingsGoal> SavingsGoals => _savingsGoals;

    public FinanceManager(Account account)
    {
        _account = account;

        _transactions = new List<Transaction>();
        _categories = new List<Category>();
        _budgets = new List<Budget>();
        _savingsGoals = new List<SavingsGoal>();

        AddDefaultCategories();
    }

    private void AddDefaultCategories()
    {
        AddCategory(new Category("Housing", "Expense"));
        AddCategory(new Category("Food", "Expense"));
        AddCategory(new Category("Transportation", "Expense"));
        AddCategory(new Category("Utilities", "Expense"));
        AddCategory(new Category("Entertainment", "Expense"));
        AddCategory(new Category("Shopping", "Expense"));
        AddCategory(new Category("Other", "Expense"));
    }

    public void AddCategory(Category category)
    {
        bool exists = _categories.Any(
            item => item.Name.Equals(
                category.Name,
                StringComparison.OrdinalIgnoreCase));

        if (!exists)
        {
            _categories.Add(category);
        }
    }

    public void AddTransaction(Transaction transaction)
    {
        _transactions.Add(transaction);
    }

    public void AddBudget(Budget budget)
    {
        _budgets.Add(budget);
    }

    public void AddSavingsGoal(SavingsGoal goal)
    {
        _savingsGoals.Add(goal);
    }

    public decimal GetCurrentBalance()
    {
        decimal balance = _account.StartingBalance;

        foreach (Transaction transaction in _transactions)
        {
            balance += transaction.GetSignedAmount();
        }

        return balance;
    }

    public decimal GetTotalIncome()
    {
        return _transactions
            .OfType<Income>()
            .Sum(transaction => transaction.Amount);
    }

    public decimal GetTotalExpenses()
    {
        return _transactions
            .OfType<Expense>()
            .Sum(transaction => transaction.Amount);
    }

    public decimal GetMonthlySpending(string category)
    {
        return _transactions
            .OfType<Expense>()
            .Where(transaction =>
                transaction.Category.Equals(
                    category,
                    StringComparison.OrdinalIgnoreCase)
                && transaction.Date.Month == DateTime.Now.Month
                && transaction.Date.Year == DateTime.Now.Year)
            .Sum(transaction => transaction.Amount);
    }

    public void DisplaySummary()
    {
        Console.WriteLine("\n===== FINANCIAL SUMMARY =====");
        Console.WriteLine($"Account: {_account.OwnerName}");
        Console.WriteLine(
            $"Starting Balance: {_account.StartingBalance:C}");
        Console.WriteLine($"Total Income: {GetTotalIncome():C}");
        Console.WriteLine($"Total Expenses: {GetTotalExpenses():C}");
        Console.WriteLine($"Current Balance: {GetCurrentBalance():C}");
    }

    public void DisplayTransactions()
    {
        Console.WriteLine("\n===== TRANSACTION HISTORY =====");

        if (_transactions.Count == 0)
        {
            Console.WriteLine("No transactions have been added.");
            return;
        }

        foreach (Transaction transaction in _transactions)
        {
            Console.WriteLine(transaction.GetDetails());
        }
    }

    public void DisplayCategories()
    {
        Console.WriteLine("\n===== EXPENSE CATEGORIES =====");

        foreach (Category category in _categories)
        {
            Console.WriteLine(category);
        }
    }

    public void DisplayBudgets()
    {
        Console.WriteLine("\n===== MONTHLY BUDGETS =====");

        if (_budgets.Count == 0)
        {
            Console.WriteLine("No budgets have been created.");
            return;
        }

        foreach (Budget budget in _budgets)
        {
            decimal spent = GetMonthlySpending(
                budget.CategoryName);

            Console.WriteLine(
                $"{budget.CategoryName}: " +
                $"Limit {budget.MonthlyLimit:C} | " +
                $"{budget.GetStatus(spent)}");
        }
    }

    public void DisplaySavingsGoals()
    {
        Console.WriteLine("\n===== SAVINGS GOALS =====");

        if (_savingsGoals.Count == 0)
        {
            Console.WriteLine("No savings goals have been created.");
            return;
        }

        foreach (SavingsGoal goal in _savingsGoals)
        {
            Console.WriteLine(
                $"{goal.Name}: {goal.SavedAmount:C} / " +
                $"{goal.TargetAmount:C} " +
                $"({goal.GetProgressPercentage():F1}%)");
        }
    }
}
