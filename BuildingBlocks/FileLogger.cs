namespace BuildingBlocks;

public static class FileLogger
{
    // Ścieżka do pliku (np. na pulpicie, albo obok pliku wykonywalnego)
    private static readonly string LogFilePath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
        "blockchain_network.log"
    );

    private static readonly SemaphoreSlim WriteSemaphore = new SemaphoreSlim(1, 1);

    public static async Task LogAsync(string message)
    {
        await WriteSemaphore.WaitAsync();

        try
        {
            string logEntry = $"[{DateTime.Now:HH:mm:ss.fff}] {message}{Environment.NewLine}";
            await File.AppendAllTextAsync(LogFilePath, logEntry);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"BŁĄD ZAPISU DO PLIKU: {ex.Message}");
        }
        finally
        {
            WriteSemaphore.Release();
        }
    }
}