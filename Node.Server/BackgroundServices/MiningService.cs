namespace Node.Server.BackgroundServices;

using BuildingBlocks.Extensions;
using BuildingBlocks.Model;

public class MiningService : BackgroundService
{
    private readonly Node _node;
    private readonly SemaphoreSlim _semaphore = new SemaphoreSlim(1, 1);
    public MiningService(Node node)
    {
        _node = node;
    }

    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _node.WriteMiningMessage("Usługa kopania uruchomiona... Czekam na transakcje");
        _node.OnTransactionAdded += MineWrapper;
        return Task.CompletedTask;
    }

    /// <summary>
    /// Metoda wywoływana przez zdarzenie OnTransactionAdded.
    /// Uruchamia właściwe kopanie w tle, chroniąc przed blokowaniem wątku eventów.
    /// </summary>
    void MineWrapper(ITransaction obj)
    {
        _ = Task.Run(() => TryStartMiningAsync());
    }
    private async Task TryStartMiningAsync()
    {
        if (_semaphore.Wait(0))
        {
            try
            {
                if (_node.PendingTransactions.Any())
                {
                    _node.WriteMiningMessage("Rozpoczynam kopanie nowego bloku...");
                    await _node.MinePendingTransactionsAsync();
                    _node.WriteMiningMessage("Nowy blok został wykopany i dodany do łańcucha!");
                }
            }
            finally
            {
                _semaphore.Release();
            }
        }
    }

    /// <summary>
    /// Czyści subskrypcje po zamknięciu hosta.
    /// </summary>
    public override Task StopAsync(CancellationToken cancellationToken)
    {
        _node.OnTransactionAdded -= MineWrapper;
        _node.WriteMiningMessage("Usługa kopania zatrzymana.");
        return base.StopAsync(cancellationToken);
    }
}
