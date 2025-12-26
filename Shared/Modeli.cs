using System.Text.Json.Serialization;

namespace Shared
{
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

    public class Response
    {
        public bool Success { get; set; }
        public string Message { get; set; }

        public Response(bool success, string message)
        {
            Success = success;
            Message = message;
        }
    }
}

