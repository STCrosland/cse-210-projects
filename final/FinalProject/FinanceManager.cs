
using System.Text.Json;

namespace ThePurchaseCalculator;

public class FinanceManager
{
    private Account _account;
    private List<Transaction> _transactions;
    private List<Category> _categories;
    private List<Budget> _budgets;
    private List<SavingsGoal> _savingsGoals;
    private readonly string _filePath = "purchase-data.json";

    public Account Account => _account;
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
        LoadData();
    }

    private void AddDefaultCategories()
    {
        string[] defaultCategories =
        {
            "Housing", "Food", "Transportation", "Utilities",
            "Entertainment", "Shopping", "Healthcare", "Education", "Other"
        };

        foreach (string category in defaultCategories)
        {
            _categories.Add(new Category(category, "Expense"));
        }
    }

    public void AddCategory(string name)
    {
        if (_categories.Any(c => c.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
        {
            Console.WriteLine("That category already exists.");
            return;
        }

        _categories.Add(new Category(name, "Expense"));
        SaveData();
    }

    public void AddTransaction(Transaction transaction)
    {
        _transactions.Add(transaction);
        SaveData();
    }

    public void UpdateTransaction(int index, decimal amount, string category, string description, DateTime date)
    {
        if (index < 0 || index >= _transactions.Count)
        {
            return;
        }

        Transaction transaction = _transactions[index];

        if (transaction is Income income)
        {
            income.UpdateIncome(amount, category, description, date);
        }
        else if (transaction is Expense expense)
        {
            expense.UpdateExpense(amount, category, description, date);
        }

        SaveData();
    }

    public void DeleteTransaction(int index)
    {
        if (index >= 0 && index < _transactions.Count)
        {
            _transactions.RemoveAt(index);
            SaveData();
        }
    }

    public void AddBudget(string category, decimal monthlyLimit)
    {
        Budget existingBudget = _budgets.FirstOrDefault(
            b => b.Category.Equals(category, StringComparison.OrdinalIgnoreCase));

        if (existingBudget != null)
        {
            existingBudget.UpdateLimit(monthlyLimit);
        }
        else
        {
            _budgets.Add(new Budget(category, monthlyLimit));
        }

        SaveData();
    }

    public void UpdateBudget(int index, decimal monthlyLimit)
    {
        if (index >= 0 && index < _budgets.Count)
        {
            _budgets[index].UpdateLimit(monthlyLimit);
            SaveData();
        }
    }

    public void DeleteBudget(int index)
    {
        if (index >= 0 && index < _budgets.Count)
        {
            _budgets.RemoveAt(index);
            SaveData();
        }
    }

    public void AddSavingsGoal(string name, decimal targetAmount)
    {
        _savingsGoals.Add(new SavingsGoal(name, targetAmount));
        SaveData();
    }

    public void AddSavings(int index, decimal amount)
    {
        if (index < 0 || index >= _savingsGoals.Count)
        {
            Console.WriteLine("Invalid savings goal selection.");
            return;
        }

        if (amount <= 0)
        {
            Console.WriteLine("Savings amount must be greater than zero.");
            return;
        }

        _savingsGoals[index].AddSavings(amount);

        SaveData();

        Console.WriteLine("\nSavings successfully added.");
        Console.WriteLine($"Goal: {_savingsGoals[index].Name}");
        Console.WriteLine($"Saved: {_savingsGoals[index].SavedAmount:C}");
        Console.WriteLine($"Target: {_savingsGoals[index].TargetAmount:C}");
        Console.WriteLine($"Remaining: {_savingsGoals[index].GetRemainingAmount():C}");
        Console.WriteLine($"Progress: {_savingsGoals[index].GetProgressPercentage():F1}%");
    }

    public void UpdateSavingsGoal(int index, string name, decimal targetAmount)
    {
        if (index >= 0 && index < _savingsGoals.Count)
        {
            _savingsGoals[index].UpdateGoal(name, targetAmount);
            SaveData();
        }
    }

    public void DeleteSavingsGoal(int index)
    {
        if (index >= 0 && index < _savingsGoals.Count)
        {
            _savingsGoals.RemoveAt(index);
            SaveData();
        }
    }

    public void UpdateAccount(string ownerName, decimal startingBalance)
    {
        _account.UpdateAccount(ownerName, startingBalance);
        SaveData();
    }

    public decimal GetCurrentBalance()
    {
        return _account.StartingBalance + _transactions.Sum(t => t.GetSignedAmount());
    }

    public decimal GetTotalIncome()
    {
        return _transactions.OfType<Income>().Sum(t => t.Amount);
    }

    public decimal GetTotalExpenses()
    {
        return _transactions.OfType<Expense>().Sum(t => t.Amount);
    }

    public decimal GetMonthlyIncome(int month, int year)
    {
        return _transactions.OfType<Income>()
            .Where(t => t.Date.Month == month && t.Date.Year == year)
            .Sum(t => t.Amount);
    }

    public decimal GetMonthlyExpenses(int month, int year)
    {
        return _transactions.OfType<Expense>()
            .Where(t => t.Date.Month == month && t.Date.Year == year)
            .Sum(t => t.Amount);
    }

    public decimal GetCategorySpending(string category, int month, int year)
    {
        return _transactions.OfType<Expense>()
            .Where(t => t.Category.Equals(category, StringComparison.OrdinalIgnoreCase)
                && t.Date.Month == month && t.Date.Year == year)
            .Sum(t => t.Amount);
    }

    public void DisplayFinancialSummary()
    {
        Console.WriteLine("\n========== FINANCIAL SUMMARY ==========");
        Console.WriteLine($"Account Owner: {_account.OwnerName}");
        Console.WriteLine($"Starting Balance: {_account.StartingBalance:C}");
        Console.WriteLine($"Total Income: {GetTotalIncome():C}");
        Console.WriteLine($"Total Expenses: {GetTotalExpenses():C}");
        Console.WriteLine($"Current Balance: {GetCurrentBalance():C}");
        Console.WriteLine("=======================================\n");
    }

    public void DisplayMonthlyReport()
    {
        int month = DateTime.Today.Month;
        int year = DateTime.Today.Year;

        Console.WriteLine($"\n========== {DateTime.Today:MMMM yyyy} REPORT ==========");
        Console.WriteLine($"Monthly Income: {GetMonthlyIncome(month, year):C}");
        Console.WriteLine($"Monthly Expenses: {GetMonthlyExpenses(month, year):C}");
        Console.WriteLine($"Monthly Difference: {GetMonthlyIncome(month, year) - GetMonthlyExpenses(month, year):C}");
        Console.WriteLine("=======================================\n");
    }

    public void DisplayTransactions()
    {
        Console.WriteLine("\n========== TRANSACTION HISTORY ==========");

        if (_transactions.Count == 0)
        {
            Console.WriteLine("No transactions found.");
        }

        for (int i = 0; i < _transactions.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_transactions[i].GetDetails()}");
        }

        Console.WriteLine("=========================================\n");
    }

    public void DisplayCategories()
    {
        Console.WriteLine("\n========== CATEGORIES ==========");

        foreach (Category category in _categories)
        {
            Console.WriteLine(category);
        }

        Console.WriteLine("================================\n");
    }

    public void DisplayBudgets()
    {
        Console.WriteLine("\n========== MONTHLY BUDGETS ==========");

        if (_budgets.Count == 0)
        {
            Console.WriteLine("No budgets created.");
        }

        foreach (Budget budget in _budgets)
        {
            decimal spent = GetCategorySpending(
                budget.Category, DateTime.Today.Month, DateTime.Today.Year);

            Console.WriteLine($"{budget.Category}: {budget.MonthlyLimit:C}");
            Console.WriteLine($"Spent: {spent:C}");
            Console.WriteLine(budget.GetStatus(spent));
            Console.WriteLine();
        }

        Console.WriteLine("=====================================\n");
    }

    public void DisplaySavingsGoals()
    {
        Console.WriteLine("\n========== SAVINGS GOALS ==========");

        if (_savingsGoals.Count == 0)
        {
            Console.WriteLine("No savings goals created.");
            Console.WriteLine("===================================");
            return;
        }

        for (int i = 0; i < _savingsGoals.Count; i++)
        {
            SavingsGoal goal = _savingsGoals[i];

            Console.WriteLine($"\n{i + 1}. {goal.Name}");
            Console.WriteLine($"Saved: {goal.SavedAmount:C}");
            Console.WriteLine($"Target: {goal.TargetAmount:C}");
            Console.WriteLine($"Remaining: {goal.GetRemainingAmount():C}");
            Console.WriteLine($"Progress: {goal.GetProgressPercentage():F1}%");
        }

        Console.WriteLine("\n===================================");
    }

    public void SaveData()
    {
        try
        {
            FinanceData data = new FinanceData
            {
                OwnerName = _account.OwnerName,
                StartingBalance = _account.StartingBalance,
                Categories = _categories.Select(c => new CategoryData
                {
                    Name = c.Name,
                    Type = c.Type
                }).ToList(),
                Transactions = _transactions.Select(t => new TransactionData
                {
                    Type = t.GetTransactionType(),
                    Date = t.Date,
                    Amount = t.Amount,
                    Category = t.Category,
                    Description = t.Description,
                    Source = t is Income income ? income.Source : ""
                }).ToList(),
                Budgets = _budgets.Select(b => new BudgetData
                {
                    Category = b.Category,
                    MonthlyLimit = b.MonthlyLimit
                }).ToList(),
                SavingsGoals = _savingsGoals.Select(g => new SavingsGoalData
                {
                    Name = g.Name,
                    TargetAmount = g.TargetAmount,
                    SavedAmount = g.SavedAmount
                }).ToList()
            };

            string json = JsonSerializer.Serialize(data, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            File.WriteAllText(_filePath, json);
        }
        catch (Exception exception)
        {
            Console.WriteLine($"Unable to save data: {exception.Message}");
        }
    }

    public void LoadData()
    {
        if (!File.Exists(_filePath))
        {
            return;
        }

        try
        {
            string json = File.ReadAllText(_filePath);
            FinanceData? data = JsonSerializer.Deserialize<FinanceData>(json);

            if (data == null)
            {
                return;
            }

            _account = new Account(
                data.OwnerName ?? _account.OwnerName,
                data.StartingBalance);

            _categories.Clear();

            foreach (CategoryData category in data.Categories ?? new List<CategoryData>())
            {
                _categories.Add(new Category(category.Name, category.Type));
            }

            _transactions.Clear();

            foreach (TransactionData transaction in data.Transactions ?? new List<TransactionData>())
            {
                if (transaction.Type == "Income")
                {
                    _transactions.Add(new Income(
                        transaction.Amount,
                        transaction.Source ?? "",
                        transaction.Description ?? "",
                        transaction.Date));
                }
                else
                {
                    _transactions.Add(new Expense(
                        transaction.Amount,
                        transaction.Category ?? "Other",
                        transaction.Description ?? "",
                        transaction.Date));
                }
            }

            _budgets.Clear();

            foreach (BudgetData budget in data.Budgets ?? new List<BudgetData>())
            {
                _budgets.Add(new Budget(budget.Category, budget.MonthlyLimit));
            }

            _savingsGoals.Clear();

            foreach (SavingsGoalData goal in data.SavingsGoals ?? new List<SavingsGoalData>())
            {
                _savingsGoals.Add(new SavingsGoal(
                    goal.Name,
                    goal.TargetAmount,
                    goal.SavedAmount));
            }
        }
        catch (Exception exception)
        {
            Console.WriteLine($"Unable to load saved data: {exception.Message}");
        }
    }

    public class FinanceData
    {
        public string OwnerName { get; set; } = "";
        public decimal StartingBalance { get; set; }
        public List<CategoryData> Categories { get; set; } = new();
        public List<TransactionData> Transactions { get; set; } = new();
        public List<BudgetData> Budgets { get; set; } = new();
        public List<SavingsGoalData> SavingsGoals { get; set; } = new();
    }

    public class CategoryData
    {
        public string Name { get; set; } = "";
        public string Type { get; set; } = "";
    }

    public class TransactionData
    {
        public string Type { get; set; } = "";
        public DateTime Date { get; set; }
        public decimal Amount { get; set; }
        public string Category { get; set; } = "";
        public string Description { get; set; } = "";
        public string Source { get; set; } = "";
    }

    public class BudgetData
    {
        public string Category { get; set; } = "";
        public decimal MonthlyLimit { get; set; }
    }

    public class SavingsGoalData
    {
        public string Name { get; set; } = "";
        public decimal TargetAmount { get; set; }
        public decimal SavedAmount { get; set; }
    }
}
