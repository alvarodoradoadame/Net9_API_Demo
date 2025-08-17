using System.Net;

namespace Interview_API.Middleware;

public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;

    public ExceptionMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception e)
        {
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            context.Response.ContentType = "application/json";
            
            var errorResponse = new {message = e.Message, stackTrace = e.StackTrace};
            await context.Response.WriteAsJsonAsync(errorResponse);
        }
    }
}