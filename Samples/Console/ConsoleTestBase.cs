using System;
using SampleBase.Interfaces;

namespace SampleBase.Console;

public abstract class ConsoleTestBase : ITestBase
{
    public string Name { get; set; }

    protected ConsoleTestBase(string title)
    {
        Name = title;
    }

    protected ConsoleTestBase()
    {
        Name = GetType().Name;
    }

    public abstract void RunTest(DisplayHelper display);

    public static void PrintInfo(string message, bool newLine = true)
    {
        ConsoleMessagePrinter.PrintInfo(message, newLine);
    }

    public static void PrintObject(object obj, bool newLine = true, ConsoleColor consoleColor = ConsoleColor.White)
    {
        ConsoleMessagePrinter.PrintObject(obj, newLine, consoleColor);
    }

    public static void PrintWarning(string message, bool newLine = true)
    {
        ConsoleMessagePrinter.PrintWarning(message, newLine);
    }

    public static void PrintError(string message, bool newLine = true)
    {
        ConsoleMessagePrinter.PrintError(message, newLine);
    }

    public static void PrintSuccess(string message, bool newLine = true)
    {
        ConsoleMessagePrinter.PrintSuccess(message, newLine);
    }

    public string? WaitToInput()
    {
        return System.Console.ReadLine();
    }

    public void WaitToContinue(string? tip = null)
    {
        if (tip != null)
            System.Console.WriteLine(tip);
        System.Console.ReadLine();
    }
}
