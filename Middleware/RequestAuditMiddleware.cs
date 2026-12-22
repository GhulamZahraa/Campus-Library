using System.Diagnostics;

namespace CampusLib.Middleware;

/// <summary>Adds a trace identifier and records lightweight request timing without logging query strings.</summary>
public sealed class RequestAuditMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestAuditMiddleware> _logger;

    public RequestAuditMiddleware(RequestDelegate next, ILogger<RequestAuditMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var requestId = Activity.Current?.TraceId.ToString() ?? context.TraceIdentifier;
        context.Response.Headers["X-CampusLib-RequestId"] = requestId;
        var timer = Stopwatch.StartNew();
        try
        {
            await _next(context);
        }
        finally
        {
            timer.Stop();
            _logger.LogInformation("{Method} {Path} responded {StatusCode} in {ElapsedMs}ms. RequestId={RequestId}",
                context.Request.Method, context.Request.Path, context.Response.StatusCode,
                timer.ElapsedMilliseconds, requestId);
        }
    }
}
