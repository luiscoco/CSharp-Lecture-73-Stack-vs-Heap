using System;

internal class Program
{
    private static void Main()
    {
        Console.WriteLine("SmallVsLargeMemoryDemo");
        Console.WriteLine(new string('=', 60));
        Console.WriteLine("This example compares small local value variables with a larger heap object.");
        Console.WriteLine();

        // These are small local value type variables, typically stored in Main's stack frame.
        int studentCount = 28;
        double classAverage = 87.4;
        bool classStarted = true;
        char roomCode = 'B';

        Console.WriteLine("Small local value type variables:");
        Console.WriteLine($"studentCount = {studentCount}");
        Console.WriteLine($"classAverage = {classAverage}");
        Console.WriteLine($"classStarted = {classStarted}");
        Console.WriteLine($"roomCode = {roomCode}");
        Console.WriteLine();

        // report is only a local reference variable.
        // The LargeReport object and its array field live on the heap.
        LargeReport report = new LargeReport
        {
            Title = "Annual Sales Report",
            Owner = "Finance Team",
            Year = 2026,
            IsArchived = false,
            TotalSales = 125000.50m,
            MonthlyTotals = new int[5000]
        };

        Console.WriteLine("Large heap object details:");
        Console.WriteLine($"Title = {report.Title}");
        Console.WriteLine($"Owner = {report.Owner}");
        Console.WriteLine($"Year = {report.Year}");
        Console.WriteLine($"IsArchived = {report.IsArchived}");
        Console.WriteLine($"TotalSales = {report.TotalSales}");
        Console.WriteLine($"MonthlyTotals length = {report.MonthlyTotals.Length}");
        Console.WriteLine();

        Console.WriteLine("Conceptual memory explanation:");
        Console.WriteLine("The local variable named report is just a reference.");
        Console.WriteLine("That reference is small, but the object it points to can be much larger.");
        Console.WriteLine("The LargeReport object and its array use heap memory.");
        Console.WriteLine();

        Console.WriteLine("Recap:");
        Console.WriteLine("Small local value variables are simple and direct.");
        Console.WriteLine("A reference variable can point to a much larger object on the heap.");
    }
}

internal class LargeReport
{
    public string Title { get; set; } = "";
    public string Owner { get; set; } = "";
    public int Year { get; set; }
    public bool IsArchived { get; set; }
    public decimal TotalSales { get; set; }
    public int[] MonthlyTotals = Array.Empty<int>();
}
