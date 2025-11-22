
namespace Node.Server.BackgroundServices;

using BuildingBlocks.Extensions;
using BuildingBlocks.Model;

public class TransactionGeneratorService : BackgroundService
{
    private readonly Node _node;
    private Random _random = new Random();

    public TransactionGeneratorService(Node node)
    {
        _node = node;
    }

    protected async override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _node.WriteTransactionMessage($"Usługa generowania transakcji uruchomiona.");
        while (!stoppingToken.IsCancellationRequested)
        {
            int delayMs = _random.Next(5000, 15000); // Losowy interwał między 5 a 15 sekund
            await Task.Delay(delayMs, stoppingToken);

            var dummyTransactionData = BitConverter.GetBytes(_random.NextDouble());
            var newTransaction = new Transaction(dummyTransactionData);

            if (_node.AddTransaction(newTransaction))
            {
                await _node.BroadcastNewTransaction(newTransaction);
                _node.WriteTransactionMessage($"Wygenerowano nową transakcję: {Convert.ToBase64String(dummyTransactionData)}. Rozgłaszamy ...");
            }
        }
    }
}
