using System.Net;
using System.Net.Sockets;
using System.Text;

namespace UDP_Server;

internal class Program
{
    static readonly int _PORT = 5001;
    static readonly int _MINVALUE = 1;
    static readonly int _MAXVALUE = 100;
    static readonly int _MAX_ATTEMPTS = 10;
    static readonly string[] _commands = { "JOIN", "GUESS", "EXIT" };

    static UdpClient _server = new UdpClient(_PORT);
    static Random _rnd = new Random();
    static Dictionary<string, ClientState> _clients = new();

    static void Main(string[] args)
    {
        Console.WriteLine($"Server started on port {_PORT}");

        while (true)
        {
            IPEndPoint endPoint = new IPEndPoint(IPAddress.Any, 0);
            byte[] data = _server.Receive(ref endPoint);
            string command = Encoding.UTF8.GetString(data).Trim();
            string key = endPoint.ToString();
            MessageHandler(key, endPoint, command);
        }
    }

    static void MessageHandler(string key, IPEndPoint endPoint, string command)
    {
        if (command.StartsWith(_commands[0]))
        {
            string name = command.Substring(_commands[0].Length + 1);
            if (_clients.ContainsKey(key))
            {
                Send(endPoint, "You are already registered");
                return;
            }

            ClientState client = new()
            {
                EndPoint = endPoint,
                Name = name,
                SecretNum = _rnd.Next(_MINVALUE, _MAXVALUE + 1),
                Attempts = 0
            };
            _clients[key] = client;
            Send(endPoint, $"Welcome {name}. Guess a number between {_MINVALUE} and {_MAXVALUE}");
            return;
        }

        if (command.StartsWith(_commands[1]))
        {
            if (!_clients.ContainsKey(key))
            {
                Send(endPoint, "You must JOIN first");
                return;
            }

            ClientState client = _clients[key];
            if (client.Attempts >= _MAX_ATTEMPTS)
            {
                Send(endPoint, $"No attempts left. The number was {client.SecretNum}");
                _clients.Remove(key);
                return;
            }

            string guessStr = command.Substring(_commands[1].Length + 1);
            if (!int.TryParse(guessStr, out int guess))
            {
                Send(endPoint, "Invalid number");
                return;
            }

            client.Attempts++;

            if (guess == client.SecretNum)
            {
                Send(endPoint, $"You won! The number was {client.SecretNum}");
                _clients.Remove(key);
            }
            else if (guess < client.SecretNum)
            {
                Send(endPoint, $"Higher! Attempts left: {_MAX_ATTEMPTS - client.Attempts}");
            }
            else
            {
                Send(endPoint, $"Lower! Attempts left: {_MAX_ATTEMPTS - client.Attempts}");
            }
            return;
        }

        if (command.StartsWith(_commands[2]))
        {
            if (_clients.ContainsKey(key))
            {
                _clients.Remove(key);
                Send(endPoint, "You have left the server");
            }
            else
            {
                Send(endPoint, "You are not connected");
            }
        }
    }

    static void Send(IPEndPoint endPoint, string message)
    {
        byte[] response = Encoding.UTF8.GetBytes(message);
        _server.Send(response, response.Length, endPoint);
    }
}