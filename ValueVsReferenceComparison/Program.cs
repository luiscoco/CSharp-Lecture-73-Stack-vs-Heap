using System;

internal class Program
{
    private static void Main()
    {
        Console.WriteLine("ValueVsReferenceComparison");
        Console.WriteLine(new string('=', 60));
        Console.WriteLine("This program compares value type copying and reference type copying.");
        Console.WriteLine();

        RunValueTypeDemo();
        Console.WriteLine();
        Console.WriteLine(new string('-', 60));
        Console.WriteLine();
        RunReferenceTypeDemo();
        Console.WriteLine();

        Console.WriteLine("Key Takeaways");
        Console.WriteLine("1. Value types copy the actual data.");
        Console.WriteLine("2. Reference types copy a reference to a heap object.");
        Console.WriteLine("3. Changing a copied value type does not affect the original.");
        Console.WriteLine("4. Changing a shared object through one reference affects both variables.");
    }

    private static void RunValueTypeDemo()
    {
        Console.WriteLine("VALUE TYPE DEMO");

        // Local int variables are value types and are typically part of the
        // current stack frame, so copying one int gives another separate value.
        int originalNumber = 15;
        int copiedNumber = originalNumber;

        Console.WriteLine($"Before change: originalNumber = {originalNumber}, copiedNumber = {copiedNumber}");

        copiedNumber = 45;

        Console.WriteLine("copiedNumber was changed to 45.");
        Console.WriteLine($"After change: originalNumber = {originalNumber}, copiedNumber = {copiedNumber}");
        Console.WriteLine("Because int is a value type, the actual number was copied.");
    }

    private static void RunReferenceTypeDemo()
    {
        Console.WriteLine("REFERENCE TYPE DEMO");

        // These local variables hold references in the stack frame.
        // The Car object itself lives on the heap.
        Car firstCar = new Car { Brand = "Toyota", Year = 2020 };
        Car secondCar = firstCar;

        Console.WriteLine(
            $"Before change: firstCar = {firstCar.Brand} {firstCar.Year}, secondCar = {secondCar.Brand} {secondCar.Year}");

        secondCar.Brand = "Toyota Updated";
        secondCar.Year = 2025;

        Console.WriteLine("secondCar changed the shared object.");
        Console.WriteLine(
            $"After change: firstCar = {firstCar.Brand} {firstCar.Year}, secondCar = {secondCar.Brand} {secondCar.Year}");
        Console.WriteLine("Because Car is a reference type, both variables point to the same heap object.");
    }
}

internal class Car
{
    public string Brand { get; set; } = "";
    public int Year { get; set; }
}
