using BuildingBlocks.Extensions;
using System.Net.WebSockets;
using System.Text.Json;

namespace BuildingBlocks.Model;

public partial class Node
{

    public async Task HandleIncomingMessage(string jsonMessage, WebSocket sourceConnection)
    {
        var p2pMessage = System.Text.Json.JsonSerializer.Deserialize<P2PMessage>(jsonMessage);

        switch (p2pMessage.Type)
        {
            case MessageType.QUERY_LATEST:
                // ➡️ Peer prosi o najnowszy blok. Odpowiadamy TYLKO do tego peera.
                var latestBlock = LocalChain.Items.Last();
                var latestBlockJson = JsonSerializer.Serialize(latestBlock);
                await SendMessage(sourceConnection, MessageType.RESPONSE_BLOCK, latestBlockJson);
                break;

            case MessageType.RESPONSE_BLOCK:
                // ... (istniejąca logika obsługi RESPONSE_BLOCK) ...
                var receivedBlock = System.Text.Json.JsonSerializer.Deserialize<Block>(p2pMessage.Data);
                if (TryAddBlock(receivedBlock!))
                {
                    // Jeśli blok poprawnie dodany, rozgłoś go do WSZYSTKICH innych peerów
                    await BroadcastNewBlock(receivedBlock!, new List<WebSocket> { sourceConnection });
                }
                else
                {
                    // Jeśli blok nie pasuje, nasz łańcuch jest przestarzały. Prosimy o cały łańcuch.
                    await SendMessage(sourceConnection, MessageType.QUERY_CHAIN);
                }
                break;

            case MessageType.QUERY_CHAIN:
                // ➡️ Peer prosi o cały łańcuch bloków. Odpowiadamy TYLKO do tego peera.
                var chainJson = JsonSerializer.Serialize(LocalChain);
                await SendMessage(sourceConnection, MessageType.RESPONSE_CHAIN, chainJson);
                break;

            case MessageType.RESPONSE_CHAIN:
                // ... (istniejąca logika obsługi RESPONSE_CHAIN) ...
                var receivedChain = System.Text.Json.JsonSerializer.Deserialize<BlockChain>(p2pMessage.Data);
                await ResolveConflicts(receivedChain!);
                break;

            case MessageType.QUERY_PEERS:
                // ➡️ Peer prosi o listę znanych peerów. Odpowiadamy TYLKO do tego peera.
                // Zwracamy adresy, ale nie ten, który pyta (żeby nie łączył się sam ze sobą)
                var peerAddresses = ActivePeerConnections
                    .Values
                    .Where(p => p.WebSocket != sourceConnection) // Wykluczenie peera, który zapytał
                    .Select(p => p.Uri)                         // Wybieramy zapisany adres URI
                    .ToList();

                var peersJson = JsonSerializer.Serialize(peerAddresses);
                await SendMessage(sourceConnection, MessageType.RESPONSE_PEERS, peersJson);
                break;
            case MessageType.RESPONSE_PEERS:
                var receivedPeers = JsonSerializer.Deserialize<List<string>>(p2pMessage.Data);
                if (receivedPeers != null)
                {
                    foreach (var peerUri in receivedPeers)
                    {
                        // Sprawdź, czy już mamy takie połączenie
                        if (!ActivePeerConnections.ContainsKey(peerUri))
                        {
                            _ = ConnectToPeer(peerUri); // Spróbuj się połączyć z nowym URI
                        }
                    }
                }
                break;
            case MessageType.NEW_TRANSACTION:
                var receivedTransaction = System.Text.Json.JsonSerializer.Deserialize<Transaction>(p2pMessage.Data);
                bool wasAdded = AddTransaction(receivedTransaction!);
                if (wasAdded)
                {
                    this.WriteNodeMessage("Otrzymano i dodano nową transakcję z peera.");
                    await BroadcastNewTransaction(receivedTransaction!);
                }
                break;
        }
    }
}
