namespace Task_1.Middleware;

public class SafeLoggingMiddleware
{
    private readonly RequestDelegate _next;

    public SafeLoggingMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext ctx)
    {
        try
        {
            await _next(ctx);
        }
        catch (Exception e)
        {
            Console.WriteLine(e.StackTrace);
            await Results.Problem(
                statusCode: StatusCodes.Status500InternalServerError,
                title: "Interval Server Error",
                detail: "Whoopsies, something happened on our end."
                ).ExecuteAsync(ctx);
        }
    }
}