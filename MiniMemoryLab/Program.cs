using System;

internal class Program
{
    private static void Main()
    {
        Console.WriteLine("MiniMemoryLab");
        Console.WriteLine(new string('=', 55));
        Console.WriteLine("Choose a demo to explore stack vs heap concepts.");
        Console.WriteLine("1. Value type copy demo");
        Console.WriteLine("2. Reference type copy demo");
        Console.WriteLine("3. Array reference demo");
        Console.WriteLine("4. Method parameter demo");
        Console.Write("Enter 1, 2, 3, or 4: ");

        string? choice = Console.ReadLine();

        Console.WriteLine();

        switch (choice)
        {
            case "1":
                RunValueTypeCopyDemo();
                break;
            case "2":
                RunReferenceTypeCopyDemo();
                break;
            case "3":
                RunArrayReferenceDemo();
                break;
            case "4":
                RunMethodParameterDemo();
                break;
            default:
                Console.WriteLine("That was not a valid choice, so no demo was run.");
                break;
        }

        Console.WriteLine();
        Console.WriteLine("What you should remember about stack vs heap");
        Console.WriteLine("1. Value types usually keep their own data, so copied values are independent.");
        Console.WriteLine("2. Reference types copy a reference, so multiple variables can share one heap object.");
        Console.WriteLine("3. Arrays are reference types, so copying an array variable does not copy all the elements.");
        Console.WriteLine("4. Passing a value type copies the value. Passing a reference type copies the reference.");
    }

    private static void RunValueTypeCopyDemo()
    {
        Console.WriteLine("VALUE TYPE COPY DEMO");

        // int is a value type, so copying it creates a new independent value.
        int original = 12;
        int copy = original;

        Console.WriteLine($"Before change: original = {original}, copy = {copy}");
        copy = 99;
        Console.WriteLine($"After change: original = {original}, copy = {copy}");
        Console.WriteLine("Explanation: the copied int has its own value, so changing copy does not affect original.");
    }

    private static void RunReferenceTypeCopyDemo()
    {
        Console.WriteLine("REFERENCE TYPE COPY DEMO");

        // The variables below hold references to a Person object on the heap.
        Person firstPerson = new Person { Name = "Emma", Age = 22 };
        Person secondPerson = firstPerson;

        Console.WriteLine($"Before change: firstPerson = {firstPerson.Name}, {firstPerson.Age}");
        Console.WriteLine($"Before change: secondPerson = {secondPerson.Name}, {secondPerson.Age}");

        secondPerson.Age = 23;

        Console.WriteLine($"After change: firstPerson = {firstPerson.Name}, {firstPerson.Age}");
        Console.WriteLine($"After change: secondPerson = {secondPerson.Name}, {secondPerson.Age}");
        Console.WriteLine("Explanation: both variables pointed to the same heap object.");
    }

    private static void RunArrayReferenceDemo()
    {
        Console.WriteLine("ARRAY REFERENCE DEMO");

        // Arrays are reference types, so these variables share one array object.
        int[] firstArray = { 1, 2, 3, 4 };
        int[] secondArray = firstArray;

        PrintArray("Before change firstArray", firstArray);
        PrintArray("Before change secondArray", secondArray);

        secondArray[2] = 99;

        PrintArray("After change firstArray", firstArray);
        PrintArray("After change secondArray", secondArray);
        Console.WriteLine("Explanation: both variables refer to the same array on the heap.");
    }

    private static void RunMethodParameterDemo()
    {
        Console.WriteLine("METHOD PARAMETER DEMO");

        int number = 5;
        Product product = new Product { Name = "Pen", Price = 2.50m };

        Console.WriteLine($"Before method calls: number = {number}");
        Console.WriteLine($"Before method calls: product = {product.Name}, {product.Price}");
        Console.WriteLine();

        ChangeNumber(number);
        ChangeProduct(product);

        Console.WriteLine();
        Console.WriteLine($"After method calls: number = {number}");
        Console.WriteLine($"After method calls: product = {product.Name}, {product.Price}");
        Console.WriteLine("Explanation: the int stayed the same because a value copy was passed.");
        Console.WriteLine("The Product changed because the method used a copied reference to the same heap object.");
    }

    private static void ChangeNumber(int number)
    {
        number = 50;
        Console.WriteLine($"Inside ChangeNumber: number = {number}");
    }

    private static void ChangeProduct(Product product)
    {
        product.Price = 3.75m;
        Console.WriteLine($"Inside ChangeProduct: product = {product.Name}, {product.Price}");
    }

    private static void PrintArray(string label, int[] values)
    {
        Console.WriteLine($"{label}: [{string.Join(", ", values)}]");
    }
}

internal class Person
{
    public string Name { get; set; } = "";
    public int Age { get; set; }
}

internal class Product
{
    public string Name { get; set; } = "";
    public decimal Price { get; set; }
}
