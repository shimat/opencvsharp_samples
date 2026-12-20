using System;
using System.Globalization;

namespace SampleBase.Console;

public static class ConsoleMessagePrinter
{
    public static void PrintColorInfo(string message, bool newLine = true, ConsoleColor consoleColor = ConsoleColor.White)
    {
        PrintObject(message, newLine, consoleColor);
    }

    public static void PrintObject(object obj, bool newLine = true, ConsoleColor consoleColor = ConsoleColor.White)
    {
        System.Console.ForegroundColor = consoleColor;
        if (newLine)
            System.Console.WriteLine(obj);
        else
            System.Console.Write(obj);
        System.Console.ResetColor();
    }

    public static void PrintInfo(string message, bool newLine = true)
    {
        PrintColorInfo(message, newLine);
    }

    public static void PrintWarning(string message, bool newLine = true)
    {
        PrintColorInfo(message, newLine, ConsoleColor.Yellow);
    }

    public static void PrintError(string message, bool newLine = true)
    {
        PrintColorInfo(message, newLine, ConsoleColor.DarkRed);
    }

    public static void PrintSuccess(string message, bool newLine = true)
    {
        PrintColorInfo(message, newLine, ConsoleColor.DarkGreen);
    }

    public static void PrintDateTime(DateTime? time, bool newLine = true)
    {
        time ??= DateTime.Now;
        PrintColorInfo(time.Value.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture), newLine);
    }

    public static void PrintTime(DateTime? time, bool newLine = true)
    {
        time ??= DateTime.Now;
        PrintColorInfo(time.Value.ToString("HH:mm:ss", CultureInfo.InvariantCulture), newLine);
    }

    public static void PrintLine(bool newLine = true)
    {
        PrintColorInfo("----------------------------------------", newLine);
    }

}
