using BuildingBlocks.Model;

namespace BuildingBlocks.Extensions;

public static class LoggerExtensions
{
    // UWAGA: Wszystkie metody zostały zmienione na 'async Task'

    public static async Task WriteBlockMessage(this IBlock block, string message)
    {
        string formattedMessage = $"[BLOCK] : {message}";

        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine(formattedMessage);
        await FileLogger.LogAsync(formattedMessage);
        Console.ResetColor();
    }

    public static async Task WriteNodeMessage(this Node node, string message)
    {
        // Skracamy ID do 4 znaków i dodajemy PORT dla łatwej identyfikacji w pliku
        string formattedMessage = $"[Node {node.Id.ToString().Substring(0, 4)}|{message}";

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine(formattedMessage);
        await FileLogger.LogAsync(formattedMessage);
        Console.ResetColor();
    }

    public static async Task WriteTransactionMessage(this Node node, string message)
    {
        string formattedMessage = $"[Node {node.Id.ToString().Substring(0, 4)} |{message}";

        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine(formattedMessage);
        await FileLogger.LogAsync(formattedMessage);
        Console.ResetColor();
    }

    public static async Task WriteMiningMessage(this Node node, string message)
    {
        string formattedMessage = $"[Node {node.Id.ToString().Substring(0, 4)} |{message}";

        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine(formattedMessage);
        await FileLogger.LogAsync(formattedMessage);
        Console.ResetColor();
    }
}