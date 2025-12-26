using Server;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using Shared;

DatabaseInitializer.Init();

TcpListener listener = new TcpListener(IPAddress.Any, 5000);
listener.Start();

Console.WriteLine("Server started on port 5000...");
CrudService service = new();

while (true)
{
    TcpClient client = await listener.AcceptTcpClientAsync();
    _ = Task.Run(() => HandleClient(client));
}

async Task HandleClient(TcpClient client)
{
    using var stream = client.GetStream();
    using var reader = new StreamReader(stream, Encoding.UTF8);
    using var writer = new StreamWriter(stream, Encoding.UTF8) { AutoFlush = true };

    string json = await reader.ReadLineAsync();
    var request = JsonSerializer.Deserialize<Request>(json);

    var response = service.Handle(request);
    await writer.WriteLineAsync(JsonSerializer.Serialize(response));

    client.Close();
}