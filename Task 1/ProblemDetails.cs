using System.Net;

namespace Task_1;

public class MyProblemDetails
{
    public string Detail { get; set; } = string.Empty;
    public Uri Instance { get; set; }
    public HttpStatusCode Code { get; set; }
    public string Title { get; set; } = string.Empty;
    public Uri Type { get; set; }
    public Guid TraceId { get; private init; } = Guid.NewGuid();
    public DateTime Timestamp { get; private init; } = DateTime.Now;

    public MyProblemDetails(string detail, Uri instance, HttpStatusCode code, string title, Uri type)
    {
        Detail = detail;
        Instance = instance;
        Code = code;
        Title = title;
        Type = type;
    }
}