using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Task_1;
using Task_1.EndpointFilters;
using Task_1.Middleware;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddProblemDetails();

var app = builder.Build();
app.UseStatusCodePages();
app.UseMiddleware<SafeLoggingMiddleware>();

app.MapGet("/", () => "Hello World!");
app.MapPost("/test", ([FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] TestDTO? dto) =>
{
    throw new Exception("Something went wrong!");
}).AddEndpointFilter<UniversalEndpointFilter>();


app.Run();