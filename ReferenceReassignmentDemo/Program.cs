using System;

internal class Program
{
    private static void Main()
    {
        Console.WriteLine("ReferenceReassignmentDemo");
        Console.WriteLine(new string('=', 60));
        Console.WriteLine("This demo shows the difference between changing an object and reassigning a reference.");
        Console.WriteLine();

        // student is a local reference variable in Main.
        // It points to a Student object on the heap.
        Student student = new Student { Name = "Liam", Grade = "B" };

        PrintStudent("Original student in Main", student);
        Console.WriteLine();

        ModifyExistingStudent(student);
        Console.WriteLine();
        Console.WriteLine("After ModifyExistingStudent returns:");
        PrintStudent("student in Main", student);
        Console.WriteLine("The original heap object was changed, so Main sees the new grade.");
        Console.WriteLine();

        ReassignStudent(student);
        Console.WriteLine();
        Console.WriteLine("After ReassignStudent returns:");
        PrintStudent("student in Main", student);
        Console.WriteLine("Main still points to the original object.");
        Console.WriteLine("Reassigning the local parameter did not replace the original variable in Main.");
    }

    private static void ModifyExistingStudent(Student student)
    {
        Console.WriteLine("Inside ModifyExistingStudent:");
        student.Grade = "A";
        PrintStudent("Local parameter after changing the object", student);
        Console.WriteLine("This modified the existing heap object.");
    }

    private static void ReassignStudent(Student student)
    {
        Console.WriteLine("Inside ReassignStudent:");

        student = new Student { Name = "Maya", Grade = "A+" };

        PrintStudent("Local parameter after reassignment", student);
        Console.WriteLine("Only the local parameter now points to this new object.");
    }

    private static void PrintStudent(string label, Student student)
    {
        Console.WriteLine($"{label}: Name = {student.Name}, Grade = {student.Grade}");
    }
}

internal class Student
{
    public string Name { get; set; } = "";
    public string Grade { get; set; } = "";
}
