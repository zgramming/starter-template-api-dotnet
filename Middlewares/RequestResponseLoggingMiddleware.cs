using System.Diagnostics;
using System.Text;

namespace StarterPackAPIV2.Middlewares;

/// <summary>
/// Middleware untuk logging semua HTTP requests dan responses
/// </summary>
public class RequestResponseLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestResponseLoggingMiddleware> _logger;

    public RequestResponseLoggingMiddleware(
        RequestDelegate next,
        ILogger<RequestResponseLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Skip logging untuk Swagger endpoints
        if (context.Request.Path.StartsWithSegments("/swagger") ||
            context.Request.Path.StartsWithSegments("/health"))
        {
            await _next(context);
            return;
        }

        var stopwatch = Stopwatch.StartNew();

        // Log Request
        await LogRequestAsync(context.Request);

        // Capture response
        var originalBodyStream = context.Response.Body;
        using var responseBody = new MemoryStream();
        context.Response.Body = responseBody;

        try
        {
            await _next(context);
        }
        finally
        {
            stopwatch.Stop();

            // Log Response
            await LogResponseAsync(context.Response, stopwatch.ElapsedMilliseconds);

            // Copy response back to original stream
            await responseBody.CopyToAsync(originalBodyStream);
        }
    }

    private async Task LogRequestAsync(HttpRequest request)
    {
        request.EnableBuffering();

        var body = string.Empty;
        if (request.ContentLength > 0 && request.ContentLength < 10000) // Max 10KB
        {
            using var reader = new StreamReader(
                request.Body,
                Encoding.UTF8,
                leaveOpen: true);

            body = await reader.ReadToEndAsync();
            request.Body.Position = 0;
        }

        _logger.LogInformation(
            "HTTP Request: {Method} {Path} {QueryString} | Body: {Body}",
            request.Method,
            request.Path,
            request.QueryString,
            string.IsNullOrEmpty(body) ? "(empty)" : body
        );
    }

    private async Task LogResponseAsync(HttpResponse response, long elapsedMs)
    {
        response.Body.Seek(0, SeekOrigin.Begin);

        var body = string.Empty;
        if (response.Body.Length > 0 && response.Body.Length < 10000) // Max 10KB
        {
            using var reader = new StreamReader(response.Body, Encoding.UTF8, leaveOpen: true);
            body = await reader.ReadToEndAsync();
            response.Body.Seek(0, SeekOrigin.Begin);
        }

        _logger.LogInformation(
            "HTTP Response: {StatusCode} | Duration: {Duration}ms | Body: {Body}",
            response.StatusCode,
            elapsedMs,
            string.IsNullOrEmpty(body) ? "(empty)" : body
        );
    }
}

/// <summary>
/// Extension method untuk mudah register middleware
/// </summary>
public static class RequestResponseLoggingMiddlewareExtensions
{
    public static IApplicationBuilder UseRequestResponseLogging(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<RequestResponseLoggingMiddleware>();
    }
}
