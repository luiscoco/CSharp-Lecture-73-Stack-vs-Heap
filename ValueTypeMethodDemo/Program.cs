using System;

internal class Program
{
    private static void Main()
    {
        Console.WriteLine("ValueTypeMethodDemo");
        Console.WriteLine(new string('=', 50));
        Console.WriteLine("A value type parameter is passed by value unless you use ref or out.");
        Console.WriteLine();

        // score is a local value type variable, so Main keeps its own copy in its stack frame.
        int score = 75;

        Console.WriteLine($"Before the method call in Main: score = {score}");
        Console.WriteLine();

        TryToChangeScore(score);

        Console.WriteLine();
        Console.WriteLine($"After the method call in Main: score = {score}");
        Console.WriteLine("score did not change in Main because the method received a copy of the value.");
    }

    private static void TryToChangeScore(int score)
    {
        Console.WriteLine("Inside TryToChangeScore:");
        Console.WriteLine($"Received score = {score}");
        Console.WriteLine("The method received a copy of the value.");

        score = 100;

        Console.WriteLine($"Changed the local copy to {score}");
        Console.WriteLine("Only the local copy changed inside this method.");
    }
}
