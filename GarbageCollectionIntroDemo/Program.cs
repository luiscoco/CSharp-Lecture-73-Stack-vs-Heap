using System;

internal class Program
{
    private static void Main()
    {
        Console.WriteLine("GarbageCollectionIntroDemo");
        Console.WriteLine(new string('=', 60));
        Console.WriteLine("Heap objects can become eligible for garbage collection when nothing references them anymore.");
        Console.WriteLine();

        // These variables are references in Main.
        // Each FileDocument object is created on the heap.
        FileDocument? documentA = new FileDocument { Title = "LessonPlan.docx" };
        FileDocument? documentB = new FileDocument { Title = "Budget.xlsx" };
        FileDocument? documentC = new FileDocument { Title = "DraftNotes.txt" };

        Console.WriteLine("Created three FileDocument objects:");
        PrintDocument("documentA", documentA);
        PrintDocument("documentB", documentB);
        PrintDocument("documentC", documentC);
        Console.WriteLine();

        documentB = null;

        Console.WriteLine("documentB was set to null.");
        Console.WriteLine("If no other reference points to that FileDocument object, it is now eligible for garbage collection.");
        PrintDocument("documentB", documentB);
        Console.WriteLine();

        documentC = new FileDocument { Title = "FinalNotes.txt" };

        Console.WriteLine("documentC was reassigned to a new FileDocument object.");
        Console.WriteLine("The old object that documentC used to point to is eligible for collection if no other references exist.");
        PrintDocument("documentC", documentC);
        Console.WriteLine();

        Console.WriteLine("Beginner-friendly explanation:");
        Console.WriteLine("Eligible for collection means the runtime is allowed to clean up that unused heap object later.");
        Console.WriteLine("It does not mean the cleanup happens immediately or at an exact predictable moment.");
        Console.WriteLine();

        Console.WriteLine("Recap:");
        Console.WriteLine("Objects on the heap stay alive while something still references them.");
        Console.WriteLine("When no references remain, the object can be collected in a future garbage collection cycle.");
    }

    private static void PrintDocument(string label, FileDocument? document)
    {
        if (document is null)
        {
            Console.WriteLine($"{label} = null");
            return;
        }

        Console.WriteLine($"{label} -> Title: {document.Title}");
    }
}

internal class FileDocument
{
    public string Title { get; set; } = "";
}
