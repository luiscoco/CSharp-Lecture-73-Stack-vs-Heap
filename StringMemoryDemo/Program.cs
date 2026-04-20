using System;

internal class Program
{
    private static void Main()
    {
        Console.WriteLine("StringMemoryDemo");
        Console.WriteLine(new string('=', 55));
        Console.WriteLine("string is a reference type, but it is immutable.");
        Console.WriteLine();

        // These variables hold references to string objects.
        // Strings behave differently because the text cannot be changed in place.
        string firstText = "Memory matters";
        string secondText = firstText;

        Console.WriteLine("Before reassignment:");
        Console.WriteLine($"firstText = \"{firstText}\"");
        Console.WriteLine($"secondText = \"{secondText}\"");
        Console.WriteLine();

        secondText = "Strings are immutable";

        Console.WriteLine("After reassigning secondText:");
        Console.WriteLine($"firstText = \"{firstText}\"");
        Console.WriteLine($"secondText = \"{secondText}\"");
        Console.WriteLine("Reassigning secondText made it point to different text.");
        Console.WriteLine("The original string was not changed.");
        Console.WriteLine();

        Console.WriteLine("Important Note");
        Console.WriteLine("Strings are reference types, but changing text usually creates a new string object.");
        Console.WriteLine("That is why firstText kept its original value when secondText was reassigned.");
    }
}
