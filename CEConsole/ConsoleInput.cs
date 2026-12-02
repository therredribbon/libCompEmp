using System;

namespace CEConsole;

public static class ConsoleInput
{
    public static string ReadString(string prompt)
    {
        Console.Write(prompt);
        return Console.ReadLine() ?? string.Empty;
    }

    public static int ReadInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            var input = Console.ReadLine();
            if (int.TryParse(input, out int result))
                return result;

            Console.WriteLine("Ошибка: введите корректное число.");
        }
    }
}