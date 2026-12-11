using System.Text;
using Microsoft.AspNetCore.Mvc;

namespace Task_1.EndpointFilters;

public class UniversalEndpointFilter : IEndpointFilter
{
    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        foreach (var argument in context.Arguments)
        {
            if (argument is null)
            {
                return Results.Problem(
                    statusCode: StatusCodes.Status400BadRequest,
                    title: "Validation error",
                    detail: "The request DTO cannot be null",
                    type: "https://tools.ietf.org/html/rfc9110#section-15.5.1",
                    extensions: new Dictionary<string, object?>
                    {
                        ["errorCode"] = "NULL_REQUEST_BODY",
                    }
                );
            }
        }

        return await next(context);
    }
}