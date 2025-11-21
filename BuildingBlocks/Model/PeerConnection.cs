using System.Net.WebSockets;

namespace BuildingBlocks.Model;

public partial class Node
{
    public class PeerConnection
    {
        public Guid Id { get; } = Guid.NewGuid();
        public string Uri { get; }
        public WebSocket WebSocket { get; }

        public PeerConnection(string uri, WebSocket webSocket)
        {
            Uri = uri;
            WebSocket = webSocket;
        }
    }
}
