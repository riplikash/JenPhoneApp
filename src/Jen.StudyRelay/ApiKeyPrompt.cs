using System.Text;

namespace Jen.StudyRelay;

internal static class ApiKeyPrompt
{
    public static string? Read(string prompt = "Paste the OpenAI API key for this relay session, then press Enter: ")
    {
        if (Console.IsInputRedirected)
            return null;

        Console.Write(prompt);
        var input = new StringBuilder();
        while (true)
        {
            var key = Console.ReadKey(intercept: true);
            switch (key.Key)
            {
                case ConsoleKey.Enter:
                    Console.WriteLine();
                    return input.ToString().Trim();
                case ConsoleKey.Escape:
                    Console.WriteLine();
                    return null;
                case ConsoleKey.Backspace when input.Length > 0:
                    input.Length--;
                    Console.Write("\b \b");
                    break;
                default:
                    if (!char.IsControl(key.KeyChar))
                    {
                        input.Append(key.KeyChar);
                        Console.Write('*');
                    }
                    break;
            }
        }
    }
}
