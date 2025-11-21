using BuildingBlocks.Extensions;
using System.Collections.Concurrent;
using System.Net;

namespace BuildingBlocks.Model;

public class Node
{
    public Guid Id { get; }
    public BlockChain LocalChain { get; set; }
    public ConcurrentBag<IPEndPoint> Peers { get; set; }
    private const int DefaultPort = 5000;

    public Node(BlockChain chain, int port = DefaultPort)
    {
        Id = Guid.NewGuid();
        LocalChain = chain ?? throw new ArgumentNullException(nameof(chain));
        Peers = new ConcurrentBag<IPEndPoint>();
        var localEndPoint = new IPEndPoint(IPAddress.Loopback, port);
        Peers.Add(localEndPoint);
    }

    public void AddPeer(string ipAddress, int port)
    {
       if (IPAddress.TryParse(ipAddress, out var ip))
        {
            Peers.Add(new IPEndPoint(ip, port));
            this.WriteNodeMessage($"Added peer: {ipAddress}:{port}");
        }
    }

    public async Task BrodcastNewBlock(IBlock newBlock)
    {
        var blockJson = System.Text.Json.JsonSerializer.Serialize(newBlock);
        foreach (var peer in Peers)
        {
            try
            {

            }
            catch (Exception ex)
            {
                this.WriteNodeMessage($"Failed to send block to {peer.Address}:{peer.Port} - {ex.Message}");
            }
        }
    }

    public async Task<bool> ResolveConflicts()
    {
        BlockChain longestChain = LocalChain;
        bool newChainFound = false;

        foreach (var peer in Peers)
        {
            //komunikacja z innymi nodami w celu pobrania ich łańcuchów bloków
            //wybieram najdłuższy i przyjmuje go jako swojego LocalChain.Items = longestChain.Items;
        }

        return true;
    }
}
