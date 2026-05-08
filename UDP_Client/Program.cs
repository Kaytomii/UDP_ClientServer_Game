using System.Net;
using System.Net.Sockets;
using System.Text;

namespace UDP_Client;

internal class Program
{
    static readonly int _PORT = 5001;
    static UdpClient _client = new();
    static IPEndPoint _serverEndPoint = new(IPAddress.Parse("127.0.0.1"), _PORT);

    static void Main(string[] args)
    {
        Console.Write("Enter your name: ");
        string? name = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(name)) return;

        Send($"JOIN:{name}");
        Thread thread = new(ReceiveLoop) { IsBackground = true };
        thread.Start();

        while (true)
        {
            string? input = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(input)) continue;

            if (input.Equals("exit", StringComparison.OrdinalIgnoreCase))
            {
                Send("EXIT");
                break;
            }
            else
            {
                Send($"GUESS:{input}");
            }
        }
    }

    static void Send(string message)
    {
        byte[] bytes = Encoding.UTF8.GetBytes(message);
        _client.Send(bytes, bytes.Length, _serverEndPoint);
    }

    static void ReceiveLoop()
    {
        IPEndPoint remote = new(IPAddress.Any, 0);
        while (true)
        {
            byte[] data = _client.Receive(ref remote);
            string response = Encoding.UTF8.GetString(data);
            Console.WriteLine(response);
        }
    }
}
