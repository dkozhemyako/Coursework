using System;
using System.Collections.Generic;

namespace StudentTestingSystem.PL.ConsoleApp;

public static class ConsoleHelpers
{
    public static int ReadInt(string prompt)
    {
        Console.Write(prompt);
        while (true)
        {
            var input = Console.ReadLine();
            if (int.TryParse(input, out int value))
                return value;

            Console.Write("Invalid number, try again: ");
        }
    }

    public static List<int> ReadIdList(string prompt)
    {
        Console.Write(prompt);
        var line = Console.ReadLine() ?? string.Empty;

        var result = new List<int>();
        if (string.IsNullOrWhiteSpace(line))
            return result;

        var parts = line.Split(',', ';');
        foreach (var p in parts)
        {
            if (int.TryParse(p.Trim(), out int id))
                result.Add(id);
        }

        return result;
    }

    public static void PressEnter(string message = "Press Enter to continue...")
    {
        Console.WriteLine(message);
        Console.ReadLine();
    }
}
