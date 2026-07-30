namespace WebApi.Middleware;

public sealed partial class ExceptionHandlingMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(
        HttpContext context,
        ILogger<ExceptionHandlingMiddleware> logger,
        IHostEnvironment environment)
    {
        try
        {
            await next(context);
        }
        catch (OperationCanceledException)
        {
            context.Response.StatusCode = StatusCodes.Status499ClientClosedRequest;
        }
        catch (Exception ex)
        {
            Log.UnhandledException(
                logger,
                ex,
                context.Request.Method,
                context.Request.Path);

            await WriteProblemDetailsAsync(context, ex, environment);
        }
    }

    private static async Task WriteProblemDetailsAsync(
        HttpContext context, Exception ex, IHostEnvironment environment)
    {
        var (status, title) = ex switch
        {
            ArgumentException => (StatusCodes.Status400BadRequest, "Bad Request"),
            UnauthorizedAccessException => (StatusCodes.Status401Unauthorized, "Unauthorized"),
            _ => (StatusCodes.Status500InternalServerError, "Internal Server Error")
        };

        context.Response.StatusCode = status;
        context.Response.ContentType = "application/problem+json";

        await context.Response.WriteAsJsonAsync(new
        {
            type = "https://tools.ietf.org/html/rfc7231#section-6.5.1",
            title,
            status,
            detail = environment.IsDevelopment()
                ? ex.ToString()
                : "An internal server error occurred.",
            instance = context.Request.Path.Value
        });
    }

    private static partial class Log
    {
        [LoggerMessage(
            EventId = 1,
            Level = LogLevel.Error,
            Message = "An unhandled exception occurred while processing {Method} {Path}")]
        public static partial void UnhandledException(
            ILogger logger,
            Exception exception,
            string method,
            string path);
    }
}