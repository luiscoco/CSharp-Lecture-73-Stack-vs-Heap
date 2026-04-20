using System;

internal class Program
{
    private static void Main()
    {
        Console.WriteLine("HeapReferenceTypesDemo");
        Console.WriteLine(new string('=', 55));
        Console.WriteLine("Reference types work differently from value types.");
        Console.WriteLine("A variable usually holds a reference to an object on the heap.");
        Console.WriteLine();

        // The local variables below are references stored in Main's stack frame.
        // The Person object they point to lives on the heap.
        Person firstPerson = new Person { Name = "Ava", Age = 30 };
        Person secondPerson = firstPerson;

        Console.WriteLine("Before modifying the object through secondPerson:");
        PrintPerson("firstPerson", firstPerson);
        PrintPerson("secondPerson", secondPerson);
        Console.WriteLine("Both variables refer to the same Person object on the heap.");
        Console.WriteLine();

        secondPerson.Name = "Ava Johnson";
        secondPerson.Age = 31;

        Console.WriteLine("After modifying the object through secondPerson:");
        PrintPerson("firstPerson", firstPerson);
        PrintPerson("secondPerson", secondPerson);
        Console.WriteLine("Both outputs changed because both variables point to the same object.");
        Console.WriteLine();

        Console.WriteLine("Recap:");
        Console.WriteLine("Reference type variables copy the reference, not the whole object.");
        Console.WriteLine("That is why two variables can point to the same heap object.");
    }

    private static void PrintPerson(string label, Person person)
    {
        Console.WriteLine($"{label} -> Name: {person.Name}, Age: {person.Age}");
    }
}

internal class Person
{
    public string Name { get; set; } = "";
    public int Age { get; set; }
}
