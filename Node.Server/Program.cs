using BuildingBlocks.Model;
using System.Net;
using System.Net.WebSockets;

var builder = WebApplication.CreateBuilder(args);

byte[] difficulty = new byte[] { 0x00, 0x00 }; //wymagam dwóch zer na pocz¹tku
var genesisBlock = new Block(System.Text.Encoding.UTF8.GetBytes("Genesis Block Data"));
var localChain = new BlockChain(difficulty, genesisBlock);
var nodePort = builder.Configuration.GetValue<int>("Port", 5000); // Pobierz port z konfiguracji lub u¿yj 5000
var myNode = new BuildingBlocks.Model.Node(localChain, nodePort);
// Add services to the container.
builder.Services.AddSingleton(myNode); // Dodanie obiektu Node jako Singleton, aby by³ dostêpny w ca³ej aplikacji
var app = builder.Build();
app.UseWebSockets();

app.Use(async (context, next) =>
{
    var node = context.RequestServices.GetRequiredService<Node>();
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

app.Run();


