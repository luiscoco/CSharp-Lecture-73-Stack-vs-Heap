using System;

internal class Program
{
    private static void Main()
    {
        Console.WriteLine("StackValueTypesDemo");
        Console.WriteLine(new string('=', 50));
        Console.WriteLine("Value types store their data directly.");
        Console.WriteLine("When you copy a value type variable, you copy the actual value.");
        Console.WriteLine();

        // Local value type variables like int, double, and bool are typically stored
        // in the stack frame of the method that is currently running.
        int firstNumber = 25;
        int secondNumber = firstNumber;
        double temperature = 21.5;
        bool isLessonComplete = false;

        Console.WriteLine("Other value type examples in this program:");
        Console.WriteLine($"temperature = {temperature}");
        Console.WriteLine($"isLessonComplete = {isLessonComplete}");
        Console.WriteLine();

        Console.WriteLine("Before changing the second int variable:");
        Console.WriteLine($"firstNumber = {firstNumber}");
        Console.WriteLine($"secondNumber = {secondNumber}");
        Console.WriteLine("secondNumber received its own copy of the value 25.");
        Console.WriteLine();

        secondNumber = 99;

        Console.WriteLine("After changing secondNumber to 99:");
        Console.WriteLine($"firstNumber = {firstNumber}");
        Console.WriteLine($"secondNumber = {secondNumber}");
        Console.WriteLine("firstNumber stayed the same because value types copy the actual value.");
        Console.WriteLine();

        Console.WriteLine("Summary:");
        Console.WriteLine("Value types make independent copies.");
        Console.WriteLine("Changing the copied variable does not change the original variable.");
    }
}
