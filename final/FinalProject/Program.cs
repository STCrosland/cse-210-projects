
namespace ThePurchaseCalculator;

public class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("==============================");
        Console.WriteLine("   THE PURCHASE CALCULATOR");
        Console.WriteLine("==============================");

        Console.Write("Enter your name: ");
        string name = ReadRequiredText();

        decimal startingBalance = ReadDecimal(
            "Enter your starting balance: ",
            true);

        Account account = new Account(name, startingBalance);

        FinanceManager manager = new FinanceManager(account);

        bool running = true;

        while (running)
        {
            Console.WriteLine("\n========== MAIN MENU ==========");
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
            Console.WriteLine("0. Exit");
            Console.WriteLine("===============================");

            int choice = ReadInt("Choose an option: ");

            switch (choice)
            {
                case 1:
                    manager.DisplaySummary();
                    break;

                case 2:
                    AddIncome(manager);
                    break;

                case 3:
                    AddExpense(manager);
                    break;

                case 4:
                    manager.DisplayTransactions();
                    break;

                case 5:
                    CreateBudget(manager);
                    break;

                case 6:
                    manager.DisplayBudgets();
                    break;

                case 7:
                    CreateSavingsGoal(manager);
                    break;

                case 8:
                    AddSavings(manager);
                    break;

                case 9:
                    manager.DisplaySavingsGoals();
                    break;

                case 10:
                    manager.DisplayCategories();
                    break;

                case 11:
                    AddCategory(manager);
                    break;

                case 0:
                    running = false;
                    Console.WriteLine(
                        "Thank you for using The Purchase Calculator!");
                    break;

                default:
                    Console.WriteLine(
                        "Invalid option. Please try again.");
                    break;
            }
        }
    }

    private static void AddIncome(FinanceManager manager)
    {
        Console.WriteLine("\n===== ADD INCOME =====");

        decimal amount = ReadDecimal("Enter income amount: ");

        Console.Write("Enter income source: ");
        string source = ReadRequiredText();

        Console.Write("Enter description: ");
        string description = ReadRequiredText();

        Income income = new Income(amount, source, description);

        manager.AddTransaction(income);

        Console.WriteLine("Income successfully added.");
    }

    private static void AddExpense(FinanceManager manager)
    {
        Console.WriteLine("\n===== ADD EXPENSE =====");

        manager.DisplayCategories();

        Console.Write("Enter expense category: ");
        string category = ReadRequiredText();

        bool categoryExists = manager.Categories.Any(
            item => item.Name.Equals(
                category,
                StringComparison.OrdinalIgnoreCase));

        if (!categoryExists)
        {
            Console.WriteLine("That category does not exist.");
            return;
        }

        decimal amount = ReadDecimal("Enter expense amount: ");

        Console.Write("Enter description: ");
        string description = ReadRequiredText();

        Expense expense = new Expense(
            amount,
            category,
            description);

        manager.AddTransaction(expense);

        Console.WriteLine("Expense successfully added.");
    }

    private static void CreateBudget(FinanceManager manager)
    {
        Console.WriteLine("\n===== CREATE BUDGET =====");

        manager.DisplayCategories();

        Console.Write("Enter category for the budget: ");
        string category = ReadRequiredText();

        bool categoryExists = manager.Categories.Any(
            item => item.Name.Equals(
                category,
                StringComparison.OrdinalIgnoreCase));

        if (!categoryExists)
        {
            Console.WriteLine("That category does not exist.");
            return;
        }

        decimal limit = ReadDecimal(
            "Enter monthly budget limit: ");

        Budget budget = new Budget(category, limit);

        manager.AddBudget(budget);

        Console.WriteLine("Budget successfully created.");
    }

    private static void CreateSavingsGoal(FinanceManager manager)
    {
        Console.WriteLine("\n===== CREATE SAVINGS GOAL =====");

        Console.Write("Enter savings goal name: ");
        string name = ReadRequiredText();

        decimal target = ReadDecimal("Enter target amount: ");

        SavingsGoal goal = new SavingsGoal(name, target);

        manager.AddSavingsGoal(goal);

        Console.WriteLine("Savings goal successfully created.");
    }

    private static void AddSavings(FinanceManager manager)
    {
        Console.WriteLine("\n===== ADD SAVINGS =====");

        if (manager.SavingsGoals.Count == 0)
        {
            Console.WriteLine(
                "You need to create a savings goal first.");
            return;
        }

        for (int i = 0; i < manager.SavingsGoals.Count; i++)
        {
            Console.WriteLine(
                $"{i + 1}. {manager.SavingsGoals[i].Name}");
        }

        int choice = ReadInt("Choose a savings goal: ");

        if (choice < 1 || choice > manager.SavingsGoals.Count)
        {
            Console.WriteLine("Invalid savings goal.");
            return;
        }

        decimal amount = ReadDecimal("Enter amount to add: ");

        SavingsGoal selectedGoal =
            manager.SavingsGoals[choice - 1];

        selectedGoal.AddSavings(amount);

        Console.WriteLine("Savings successfully added.");
    }

    private static void AddCategory(FinanceManager manager)
    {
        Console.WriteLine("\n===== ADD EXPENSE CATEGORY =====");

        Console.Write("Enter new category name: ");
        string name = ReadRequiredText();

        bool categoryExists = manager.Categories.Any(
            item => item.Name.Equals(
                name,
                StringComparison.OrdinalIgnoreCase));

        if (categoryExists)
        {
            Console.WriteLine("That category already exists.");
            return;
        }

        Category category = new Category(name, "Expense");

        manager.AddCategory(category);

        Console.WriteLine("Category successfully added.");
    }

    private static string ReadRequiredText()
    {
        while (true)
        {
            string input = Console.ReadLine() ?? "";

            if (!string.IsNullOrWhiteSpace(input))
            {
                return input.Trim();
            }

            Console.Write("Please enter a value: ");
        }
    }

    private static decimal ReadDecimal(
        string prompt,
        bool allowZero = false)
    {
        while (true)
        {
            Console.Write(prompt);

            if (decimal.TryParse(
                Console.ReadLine(),
                out decimal value))
            {
                if (allowZero && value >= 0)
                {
                    return value;
                }

                if (!allowZero && value > 0)
                {
                    return value;
                }
            }

            Console.WriteLine(
                allowZero
                    ? "Enter a valid amount of zero or more."
                    : "Enter an amount greater than zero.");
        }
    }

    private static int ReadInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);

            if (int.TryParse(
                Console.ReadLine(),
                out int value))
            {
                return value;
            }

            Console.WriteLine("Please enter a valid number.");
        }
    }
}
