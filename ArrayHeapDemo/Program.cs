using System;

internal class Program
{
    private static void Main()
    {
        Console.WriteLine("ArrayHeapDemo");
        Console.WriteLine(new string('=', 50));
        Console.WriteLine("Arrays are reference types, so they usually live on the heap.");
        Console.WriteLine();

        // The local array variables are references.
        // They point to the same array object on the heap.
        int[] firstArray = { 10, 20, 30, 40 };
        int[] secondArray = firstArray;

        Console.WriteLine("Before changing the array through secondArray:");
        PrintArray("firstArray", firstArray);
        PrintArray("secondArray", secondArray);
        Console.WriteLine();

        secondArray[1] = 99;

        Console.WriteLine("After changing secondArray[1] to 99:");
        PrintArray("firstArray", firstArray);
        PrintArray("secondArray", secondArray);
        Console.WriteLine("Both variables show the same change because both refer to the same array object.");
        Console.WriteLine();

        Console.WriteLine("Summary:");
        Console.WriteLine("Copying an array variable copies the reference, not all the elements.");
        Console.WriteLine("That is why changing the array through one variable is visible through the other.");
    }

    private static void PrintArray(string label, int[] numbers)
    {
        Console.WriteLine($"{label}: [{string.Join(", ", numbers)}]");
    }
}
