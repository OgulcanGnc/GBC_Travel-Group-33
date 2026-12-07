using System.Diagnostics;

namespace GBC_Travel.Middleware;

/// <summary>Custom middleware: logs the path and the response status code of every request.</summary>
public class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestLoggingMiddleware> _logger;

    public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var watch = Stopwatch.StartNew();
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "{Method} {Path} threw an unhandled exception", context.Request.Method, context.Request.Path);
            throw;   // the exception handler in Program.cs shows the error page
        }
        finally
        {
            watch.Stop();
            _logger.LogInformation("{Method} {Path}{Query} -> {StatusCode} ({Elapsed} ms)",
                context.Request.Method, context.Request.Path, context.Request.QueryString,
                context.Response.StatusCode, watch.ElapsedMilliseconds);
        }
    }
}
