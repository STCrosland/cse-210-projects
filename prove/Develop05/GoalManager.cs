
using System;
using System.Collections.Generic;
using System.IO;

public class GoalManager
{
    private List<Goal> _goals = new List<Goal>();
    private int _score;
    private const string FileName = "goals.txt";

    public GoalManager()
    {
        LoadGoals();
    }

    public void Start()
    {
        bool running = true;

        while (running)
        {
            Console.WriteLine();
            Console.WriteLine($"You have {_score} points.");
            Console.WriteLine("1. Create New Goal");
            Console.WriteLine("2. List Goals");
            Console.WriteLine("3. Record Goal Event");
            Console.WriteLine("4. Save Goals");
            Console.WriteLine("5. Load Goals");
            Console.WriteLine("6. Quit");
            Console.Write("Select an option: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    CreateGoal();
                    break;
                case "2":
                    DisplayGoals();
                    break;
                case "3":
                    RecordGoal();
                    break;
                case "4":
                    SaveGoals();
                    break;
                case "5":
                    LoadGoals();
                    break;
                case "6":
                    running = false;
                    break;
                default:
                    Console.WriteLine("Invalid option.");
                    break;
            }
        }
    }

    public void CreateGoal()
    {
        Console.WriteLine("1. Simple Goal");
        Console.WriteLine("2. Eternal Goal");
        Console.WriteLine("3. Checklist Goal");
        Console.Write("Select a goal type: ");

        string type = Console.ReadLine();

        Console.Write("Enter goal name: ");
        string name = Console.ReadLine();

        Console.Write("Enter goal description: ");
        string description = Console.ReadLine();

        int points = ReadNumber("Enter points: ");

        if (type == "1")
        {
            _goals.Add(new SimpleGoal(name, description, points));
        }
        else if (type == "2")
        {
            _goals.Add(new EternalGoal(name, description, points));
        }
        else if (type == "3")
        {
            int target = ReadNumber("Enter completion target: ");
            int bonus = ReadNumber("Enter bonus points: ");

            if (target <= 0)
            {
                Console.WriteLine("Target must be greater than zero.");
                return;
            }

            _goals.Add(new ChecklistGoal(name, description, points, target, bonus));
        }
        else
        {
            Console.WriteLine("Invalid goal type.");
            return;
        }

        Console.WriteLine("Goal created successfully.");
    }

    public void DisplayGoals()
    {
        Console.WriteLine("\nYour Goals:");

        if (_goals.Count == 0)
        {
            Console.WriteLine("You have no goals.");
            return;
        }

        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetDetailsString()}");
        }
    }

    public void RecordGoal()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("There are no goals to record.");
            return;
        }

        DisplayGoals();

        int choice = ReadNumber("Which goal did you accomplish? ");

        if (choice < 1 || choice > _goals.Count)
        {
            Console.WriteLine("Invalid goal number.");
            return;
        }

        Goal goal = _goals[choice - 1];

        if (goal.IsComplete())
        {
            Console.WriteLine("This goal is already complete.");
            return;
        }

        goal.RecordEvent();
        _score += goal.GetPoints();

        if (goal is ChecklistGoal checklist && checklist.IsComplete())
        {
            _score += checklist.GetBonus();
            Console.WriteLine($"You earned {checklist.GetBonus()} bonus points!");
        }

        Console.WriteLine($"You now have {_score} points.");
    }

    public void SaveGoals()
    {
        try
        {
            using (StreamWriter writer = new StreamWriter(FileName))
            {
                writer.WriteLine(_score);

                foreach (Goal goal in _goals)
                {
                    writer.WriteLine(goal.GetStringRepresentation());
                }
            }

            Console.WriteLine("Goals and points saved successfully.");
        }
        catch (IOException ex)
        {
            Console.WriteLine($"Unable to save goals: {ex.Message}");
        }
    }

    public void LoadGoals()
    {
        try
        {
            if (!File.Exists(FileName))
            {
                Console.WriteLine("No saved goals file found. Starting a new quest.");
                return;
            }

            string[] lines = File.ReadAllLines(FileName);

            if (lines.Length == 0 || !int.TryParse(lines[0], out int loadedScore))
            {
                Console.WriteLine("The save file is empty or invalid.");
                return;
            }

            List<Goal> loadedGoals = new List<Goal>();

            for (int i = 1; i < lines.Length; i++)
            {
                string[] parts = lines[i].Split('|');

                if (parts[0] == "SimpleGoal" && parts.Length == 5)
                {
                    SimpleGoal goal = new SimpleGoal(
                        parts[1],
                        parts[2],
                        int.Parse(parts[3])
                    );

                    goal.SetComplete(bool.Parse(parts[4]));
                    loadedGoals.Add(goal);
                }
                else if (parts[0] == "EternalGoal" && parts.Length == 4)
                {
                    loadedGoals.Add(new EternalGoal(
                        parts[1],
                        parts[2],
                        int.Parse(parts[3])
                    ));
                }
                else if (parts[0] == "ChecklistGoal" && parts.Length == 7)
                {
                    ChecklistGoal goal = new ChecklistGoal(
                        parts[1],
                        parts[2],
                        int.Parse(parts[3]),
                        int.Parse(parts[5]),
                        int.Parse(parts[6])
                    );

                    goal.SetAmountCompleted(int.Parse(parts[4]));
                    loadedGoals.Add(goal);
                }
                else
                {
                    Console.WriteLine($"Skipping invalid goal on line {i + 1}.");
                }
            }

            _goals = loadedGoals;
            _score = loadedScore;

            Console.WriteLine("Goals loaded successfully.");
            Console.WriteLine($"Loaded {_goals.Count} goals.");
            Console.WriteLine($"Current score: {_score}");
        }
        catch (Exception ex) when (
            ex is IOException ||
            ex is FormatException ||
            ex is OverflowException)
        {
            Console.WriteLine($"Unable to load goals: {ex.Message}");
        }
    }

    private int ReadNumber(string prompt)
    {
        int number;

        while (true)
        {
            Console.Write(prompt);

            if (int.TryParse(Console.ReadLine(), out number))
            {
                return number;
            }

            Console.WriteLine("Please enter a valid number.");
        }
    }
}
