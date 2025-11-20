using BuildingBlocks.Model;
using System.Transactions;

//Node node = new Node();
Console.WriteLine("Welcome to MiniBlockchain CLI");

//while (true)
//{
//    Console.Write("> ");
//    var input = Console.ReadLine();
//    if (string.IsNullOrEmpty(input)) continue;

//    var parts = input.Split(' ');
//    var command = parts[0].ToLower();

//    switch (command)
//    {
//        case "show-chain":
//            node.Blockchain.Print();
//            break;

//        case "new-tx":
//            if (parts.Length < 4)
//            {
//                Console.WriteLine("Usage: new-tx <from> <to> <amount>");
//                break;
//            }
//            //var tx = new Transaction
//            //{
//            //    From = parts[1],
//            //    To = parts[2],
//            //    Amount = decimal.Parse(parts[3])
//            //};
//            //node.Mempool.Add(tx);
//            //node.BroadcastTransaction(tx);
//            Console.WriteLine($"Transaction {tx.Id} created");
//            break;

//        case "mine":
//            if (node.Mempool.HasTransactions())
//            {
//                var block = new Block(node.Mempool.GetTransactions());
//                block.PreviousHash = node.Blockchain.LastBlockHash();
//                block.MineHash(difficulty);
//                node.Blockchain.Add(block);
//                node.Mempool.Clear();
//                node.BroadcastBlock(block);
//                Console.WriteLine($"Block mined: {block.Hash}");
//            }
//            else
//            {
//                Console.WriteLine("No transactions to mine");
//            }
//            break;

//        case "show-mempool":
//            node.Mempool.Print();
//            break;

//        case "connect":
//            if (parts.Length < 3) { Console.WriteLine("Usage: connect <ip> <port>"); break; }
//            var peer = new NodeInfo(parts[1], int.Parse(parts[2]));
//            node.ConnectToNetwork(peer);
//            Console.WriteLine($"Connected to {peer.Ip}:{peer.Port}");
//            break;

//        case "peers":
//            node.Peers.ForEach(p => Console.WriteLine($"{p.Ip}:{p.Port}"));
//            break;

//        case "exit":
//            return;

//        default:
//            Console.WriteLine("Unknown command");
//            break;
//    }
}