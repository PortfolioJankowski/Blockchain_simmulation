using BuildingBlocks.Model;
using Node.Server.BackgroundServices;
using System.Net.WebSockets;

var builder = WebApplication.CreateBuilder(args);
var seedPeers = new List<string> {
    "ws://localhost:5000/ws", 
    "ws://localhost:5002/ws"
};

byte[] difficulty = new byte[] { 0x00, 0x00 }; //wymagam dwóch zer na pocz¹tku
var genesisBlock = new Block(System.Text.Encoding.UTF8.GetBytes("Genesis Block Data"));
var localChain = new BlockChain(difficulty, genesisBlock);

int nodePort = 5000;
if (args.Length > 0 && int.TryParse(args[0], out int parsedPort))
{
    nodePort = parsedPort;
}
var myNode = new BuildingBlocks.Model.Node(localChain, nodePort);
// Add services to the container.
builder.WebHost.UseUrls($"http://localhost:{nodePort}");
builder.Services.AddSingleton(myNode); // Dodanie obiektu Node jako Singleton, aby by³ dostêpny w ca³ej aplikacji
builder.Services.AddHostedService<TransactionGeneratorService>();
builder.Services.AddHostedService<MiningService>();

var app = builder.Build();
app.UseWebSockets();

app.Use(async (context, next) =>
{
    var node = context.RequestServices.GetRequiredService<BuildingBlocks.Model.Node>();
    if (context.Request.Path == "/ws")
    {
        if (context.WebSockets.IsWebSocketRequest)
        {
            WebSocket webSocket = await context.WebSockets.AcceptWebSocketAsync();
            await node.HandleIncomingConnection(webSocket, context.Connection.RemoteIpAddress);
        }
        else
        {
            context.Response.StatusCode = 400;
        }
    }
    else
    {
        await next();
    }
});


app.UseHttpsRedirection();

var appTask = app.RunAsync();


await myNode.BootstrapNetwork(seedPeers);

Console.WriteLine($"Wêze³ uruchomiony na porcie {nodePort}. Naciœnij Enter, aby zakoñczyæ.");
Console.ReadLine();

await appTask;