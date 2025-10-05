using System.Net;
using System.Net.Sockets;
using System.Text;

class UdpChatClient
{
    private const int serverPort = 9000;
    private UdpClient? client;
    private IPEndPoint? serverEndpoint;

    public async Task StartAsync()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.Title = "КЛІЄНТСЬКА СТОРОНА";
        var serverIp = "127.0.0.1";
        serverEndpoint = new IPEndPoint(IPAddress.Parse(serverIp), serverPort);

        client = new UdpClient(0);
        await ConnectToServerAsync();

        AppDomain.CurrentDomain.ProcessExit += async (s, e) => await SendDisconnectMessageAsync();

        _ = Task.Run(ReceiveMessagesAsync);
        await SendMessagesAsync();
    }

    private async Task ConnectToServerAsync()
    {
        while (true)
        {
            try
            {
                client.Connect(serverEndpoint);
                await SendInitialMessageAsync();
                Console.WriteLine("Підключено до сервера.");
                break;
            }
            catch (SocketException)
            {
                Console.WriteLine("Очікування підключення до сервера...");
                await Task.Delay(1000);
            }
        }
    }

    private async Task SendInitialMessageAsync()
    {
        var initialMessage = "Клієнт підключився";
        var data = Encoding.UTF8.GetBytes(initialMessage);
        await client.SendAsync(data, data.Length);
    }

    private async Task SendDisconnectMessageAsync()
    {
        var disconnectMessage = "off";
        var data = Encoding.UTF8.GetBytes(disconnectMessage);
        await client.SendAsync(data, data.Length);
    }

    private async Task ReceiveMessagesAsync()
    {
        while (true)
        {
            var result = await client.ReceiveAsync();
            var message = Encoding.UTF8.GetString(result.Buffer);
            Console.WriteLine(message);
        }
    }

    private async Task SendMessagesAsync()
    {
        while (true)
        {
            Console.Write("Надішліть повідомлення на сервер: ");
            var message = Console.ReadLine();
            var data = Encoding.UTF8.GetBytes(message);
            await client.SendAsync(data, data.Length);

            if (message == "off")
                break;
        }

        client.Close();
        Console.WriteLine("Відключено від сервера.");
    }

    static async Task Main() => await new UdpChatClient().StartAsync();
}