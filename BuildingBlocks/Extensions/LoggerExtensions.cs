using BuildingBlocks.Model;

namespace BuildingBlocks.Extensions
{
    public static class LoggerExtensions
    {
        public static void WriteBlockMessage(this IBlock block, string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"[Block] : {message}");
        }

        public static void WriteNodeMessage(this Node node, string message)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"[Node {node.Id}] : {message}");
        }
    }
}
