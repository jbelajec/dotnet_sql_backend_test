using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using Shared;

while (true)
{
    Console.WriteLine("1-CREATE  2-READ  3-UPDATE  4-DELETE  0-EXIT");
    string choice = Console.ReadLine();

    if (choice == "0") break;

    var request = new Request
    {
        Action = choice switch
        {
            "1" => "CREATE",
            "2" => "READ",
            "3" => "UPDATE",
            "4" => "DELETE",
            _ => ""
        }
    };

    if (request.Action == "READ")
    {
        Console.WriteLine("1-READ ALL  2-BY ID  0-BACK");
        string new_choice = Console.ReadLine();

        if (new_choice == "0") continue;

        var read_request = new Request
        {
            Action = new_choice switch
            {
                "1" => "READ ALL",
                "2" => "READ ID",
                _ => ""
            }
        };

        if (read_request.Action != "READ ALL")
        {
            read_request.Data = new Character();
            Console.WriteLine("ID: ");
            read_request.Data.Id = int.Parse(Console.ReadLine());
        }

        Send(read_request);

    }

    if (request.Action != "READ")
    {
        request.Data = new Character();
        Console.Write("ID: ");
        request.Data.Id = int.Parse(Console.ReadLine());

        if (request.Action != "DELETE")
        {
            Console.Write("Title: ");
            request.Data.Title = Console.ReadLine();
            Console.Write("Desc: ");
            request.Data.Desc = Console.ReadLine();
        }
        Send(request);
    }
}

void Send(Request req)
{
    using TcpClient client = new("127.0.0.1", 5000);
    using var stream = client.GetStream();
    using var writer = new StreamWriter(stream, Encoding.UTF8) { AutoFlush = true };
    using var reader = new StreamReader(stream, Encoding.UTF8);

    string json = JsonSerializer.Serialize(req);
    writer.WriteLine(json);

    string response = reader.ReadLine();
    Console.WriteLine($"Server: {response}\n");
}

public class Character
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Desc { get; set; }
}

public class Request
{
    public string Action { get; set; }
    public Character Data { get; set; }
}