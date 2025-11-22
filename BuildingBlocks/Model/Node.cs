using BuildingBlocks.Extensions;
using System.Collections.Concurrent;
using System.Net;
using System.Net.WebSockets;
using System.Text;
using System.Text.Json;

namespace BuildingBlocks.Model;

public partial class Node
{
    public Guid Id { get; }
    public BlockChain LocalChain { get; set; }
    public ConcurrentDictionary<string, PeerConnection> ActivePeerConnections { get; }
    public List<ITransaction> PendingTransactions { get; } = new List<ITransaction>();
    public ClientWebSocket WebSocketClient { get; }

    private const int DefaultPort = 5000;
    private readonly object _mempoolLock = new object();

    public Node(BlockChain chain, int port = DefaultPort)
    {
        Id = Guid.NewGuid();
        LocalChain = chain ?? throw new ArgumentNullException(nameof(chain));
        ActivePeerConnections = new ConcurrentDictionary<string, PeerConnection>();
    }

    public async Task BootstrapNetwork(IEnumerable<string> seedUris)
    {
        foreach (var uri in seedUris)
        {
            _ = ConnectToPeer(uri); //Fire and Forget
        }
    }

    public async Task ConnectToPeer(string peerUri)
    {
        var client = new ClientWebSocket();
        try
        {
            Uri uri = new Uri(peerUri);
            await client.ConnectAsync(uri, CancellationToken.None);
            Guid peerConnectionId = Guid.NewGuid();
            var peer = new PeerConnection(peerUri, client);
            ActivePeerConnections.TryAdd(peerUri, peer);
            this.WriteNodeMessage($"Pomyślnie połączono z {peerUri} (ID: {peerConnectionId}). Rozpoczynam nasłuchiwanie.");
            
            _ = ReceiveLoop(peer); //nasłuchuje w tle dla tego połaczenia
            await SendMessage(client, MessageType.QUERY_PEERS); //pytam o listę peerów aby rozszerzyć sieć

        }
        catch (Exception ex) 
        {
            this.WriteNodeMessage($"Błąd połączenia z {peerUri}: {ex.Message}");
        }
    }

    public async Task ReceiveLoop(PeerConnection peer)
    {
        var webSocket = peer.WebSocket;
        var buffer = new byte[1024 * 4];
        try
        {
            while (peer.WebSocket.State == WebSocketState.Open) 
            {
                var result = await peer.WebSocket.ReceiveAsync(new ArraySegment<byte>(buffer),
                    CancellationToken.None);

                if (result.MessageType == WebSocketMessageType.Close)
                {
                    await peer.WebSocket.CloseAsync(
                        result.CloseStatus.Value,
                        result.CloseStatusDescription,
                        CancellationToken.None );
                    break;
                };

                if (result.MessageType == WebSocketMessageType.Text)
                {
                    var message = Encoding.UTF8.GetString(buffer, 0, result.Count);
                    await HandleIncomingMessage(message, webSocket);
                }
            }
        }
        catch (Exception ex)
        {
            this.WriteNodeMessage($"Błąd w pętli odbioru dla {peer.Uri}: {ex.Message}");
        }
        finally
        {
            // Połączenie zostało przerwane, usuń je z listy za pomocą klucza URI
            ActivePeerConnections.TryRemove(peer.Uri, out _);
            this.WriteNodeMessage($"Połączenie z {peer.Uri} zamknięte i usunięte.");
        }
    }

    public async Task SendMessage(WebSocket connection, MessageType type, string? data = null)
    {
        var msg = new P2PMessage()
        {
            Data = data ?? string.Empty,
            Type = type
        };

        var msgJson = JsonSerializer.Serialize(msg);
        var bytes = Encoding.UTF8.GetBytes(msgJson);

        if (connection.State == WebSocketState.Open)
        {
            await connection.SendAsync(
                new ArraySegment<byte>(bytes, 0, bytes.Length),
                WebSocketMessageType.Text,
                true,
                CancellationToken.None);
        }
    }

    public async Task BroadcastNewBlock(IBlock newBlock, IEnumerable<WebSocket>? excludeConnections = null)
    {
        var blockJson = JsonSerializer.Serialize(newBlock);

        // Lista połączeń do wykluczenia (jeśli jest pusta, to jest pusta lista, a nie null)
        var excluded = excludeConnections?.ToList() ?? new List<WebSocket>();

        foreach (var connection in ActivePeerConnections.Values)
        {
            // Sprawdź, czy dane połączenie NIE znajduje się na liście wykluczonych
            if (connection.WebSocket.State == WebSocketState.Open && !excluded.Contains(connection.WebSocket))
            {
                await SendMessage(connection.WebSocket, MessageType.RESPONSE_BLOCK, blockJson);
            }
        }
    }

    public async Task BroadcastNewTransaction(ITransaction newTransaction)
    {
        var transactionJson = JsonSerializer.Serialize(newTransaction);
        foreach (var connection in ActivePeerConnections.Values)
        {
            if (connection.WebSocket.State == WebSocketState.Open)
            {
                await SendMessage(connection.WebSocket, MessageType.NEW_TRANSACTION, transactionJson);
            }
        }
    }

    public async Task BroadcastQueryChain()
    {
        foreach (var connection in ActivePeerConnections.Values)
        {
            await SendMessage(connection.WebSocket, MessageType.QUERY_CHAIN);
        }
    }

    public async Task<bool> ResolveConflicts(BlockChain? receivedChain)
    {
        if (receivedChain is null || !receivedChain.Any())
        {
            this.WriteNodeMessage("Otrzymany łańcuch jest pusty.");
            return false;
        }

        if (!receivedChain.IsValid())
        {
            this.WriteNodeMessage("Otrzymany łańcuch jest niepoprawny (invalid hash/links).");
            return false;
        }

        if (receivedChain.Count > LocalChain.Count)
        {
            LocalChain.Items = receivedChain.Items;
            this.WriteNodeMessage($"Lokalny łańcuch zastąpiony dłuższym (długość: {LocalChain.Count}).");
            return true;
        }
        else
        {
            this.WriteNodeMessage($"Odrzucono łańcuch (długość: {receivedChain.Count}). Lokalny jest dłuższy/równy ({LocalChain.Count}).");
            return false;
        }
    }

    public bool TryAddBlock(IBlock? receivedBlock)
    {
        if (receivedBlock is null) return false;
        LocalChain.Add(receivedBlock);
        return true;
    }

    public event Action<ITransaction>? OnTransactionAdded;
    public bool AddTransaction(ITransaction? transaction)
    {
        lock (_mempoolLock)
        {
            if (transaction is null) return false;
            if (PendingTransactions.Any(t => t.Id == transaction.Id))
            {
                this.WriteNodeMessage($"[Mempool] Odrzucono transakcję ID: {transaction.Id} - jest duplikatem.");
                return false; // Transakcja już istnieje w mempoolu
            }
            PendingTransactions.Add(transaction);
            OnTransactionAdded?.Invoke(transaction);
            this.WriteNodeMessage($"Dodano nową transakcję do mempoola. Łączna liczba transakcji: {PendingTransactions.Count}");
            return true;
        }
    }

    public async Task MinePendingTransactionsAsync()
    {
        Block newBlock;
        List<ITransaction> transactionsToMine;

        lock (_mempoolLock)
        {
            if (!PendingTransactions.Any())
            {
                this.WriteNodeMessage("Brak transakcji do wykopania.");
                return;
            }
            // Kopiowanie transakcji do nowego bloku
            transactionsToMine = new List<ITransaction>(PendingTransactions);

            using var memoryStream = new MemoryStream();
            foreach (var tx in transactionsToMine)
            {
                var txJson = JsonSerializer.SerializeToUtf8Bytes(tx);
                memoryStream.Write(txJson, 0, txJson.Length);
            }
            newBlock = new Block(memoryStream.ToArray());
            newBlock.PreviousHash = LocalChain.Items.Last().Hash;
            newBlock.Hash = newBlock.MineHash(LocalChain.Difficulty);

            // Dodaj nowy blok do swojego łańcucha
            LocalChain.Add(newBlock);
            PendingTransactions.Clear();
            this.WriteNodeMessage("Wydobyto nowy blok i dodano do łańcucha.");
        }

        await BroadcastNewBlock(newBlock);
    }

    public async Task HandleIncomingConnection(WebSocket webSocket, IPAddress? remoteIpAddress)
    {
        string connectionKey = $"Incoming_{Guid.NewGuid()}";

        // UWAGA: Nie znamy portu, na którym nasłuchuje peer, więc to jest tylko identyfikator, a nie pełny URI do ponownego połączenia.
        string descriptiveUri = remoteIpAddress != null ? $"ws://{remoteIpAddress}/ws" : connectionKey;

        var peer = new PeerConnection(descriptiveUri, webSocket);

        if (ActivePeerConnections.TryAdd(connectionKey, peer))
        {
            this.WriteNodeMessage($"[Serwer] Zaakceptowano nowe połączenie: {connectionKey} od {remoteIpAddress}");

            // Po akceptacji połączenia, prosimy peera o jego najnowszy blok i listę peerów
            await SendMessage(webSocket, MessageType.QUERY_LATEST);
            await SendMessage(webSocket, MessageType.QUERY_PEERS);

            // Rozpoczęcie pętli odbioru
            await ReceiveLoop(peer);
        }
        else
        {
            // Jeśli z jakiegoś powodu dodanie nie powiodło się, zamknij połączenie
            await webSocket.CloseAsync(WebSocketCloseStatus.ProtocolError, "Could not register connection.", CancellationToken.None);
        }
    }
}
