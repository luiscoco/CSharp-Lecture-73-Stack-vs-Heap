using System;

internal class Program
{
    private static void Main()
    {
        Console.WriteLine("StackFrameDemo");
        Console.WriteLine(new string('=', 55));
        Console.WriteLine("Each method call creates its own stack frame with its own local variables.");
        Console.WriteLine();

        // Main has its own stack frame and its own local variables.
        int mainValue = 10;
        string mainMessage = "Main is running";

        Console.WriteLine("Entered Main.");
        Console.WriteLine($"Main locals -> mainValue: {mainValue}, mainMessage: {mainMessage}");
        Console.WriteLine("Calling MethodA. MethodA will get its own stack frame.");
        Console.WriteLine();

        MethodA();

        Console.WriteLine();
        Console.WriteLine("Back in Main after MethodA returned.");
        Console.WriteLine("MethodA's stack frame is gone, but Main's frame is still active until Main finishes.");
        Console.WriteLine();

        Console.WriteLine("Summary:");
        Console.WriteLine("Main, MethodA, and MethodB each had their own local variables.");
        Console.WriteLine("Those local variables lived inside separate stack frames during the method calls.");
    }

    private static void MethodA()
    {
        // MethodA gets a new stack frame when it is called.
        int aNumber = 20;
        string aText = "Hello from MethodA";

        Console.WriteLine("Entered MethodA.");
        Console.WriteLine($"MethodA locals -> aNumber: {aNumber}, aText: {aText}");
        Console.WriteLine("Calling MethodB. MethodB gets another separate stack frame.");
        Console.WriteLine();

        MethodB();

        Console.WriteLine();
        Console.WriteLine("Exiting MethodA.");
    }

    private static void MethodB()
    {
        // MethodB also gets its own stack frame and its own local variables.
        int bNumber = 30;
        bool isDeepestCall = true;

        Console.WriteLine("Entered MethodB.");
        Console.WriteLine($"MethodB locals -> bNumber: {bNumber}, isDeepestCall: {isDeepestCall}");
        Console.WriteLine("MethodB has its own stack frame that is separate from Main and MethodA.");
        Console.WriteLine("Exiting MethodB.");
    }
}
