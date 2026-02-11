namespace CryptoSimulator.Api.Middleware;

/// <summary>
/// Middleware that adds security headers to all responses.
/// </summary>
public sealed class SecurityHeadersMiddleware(RequestDelegate next)
{
    public Task InvokeAsync(HttpContext context)
    {
        // Add security headers before processing the request
        // This ensures they're present even if something goes wrong

        var headers = context.Response.Headers;

        // Prevent MIME type sniffing - forces browser to use declared content type
        headers.XContentTypeOptions = "nosniff";

        // Prevent clickjacking - don't allow embedding in iframes
        headers.XFrameOptions = "DENY";

        // Legacy XSS protection for older browsers
        // Modern browsers use CSP instead
        headers["X-XSS-Protection"] = "1; mode=block";

        // Control referrer information sent with requests
        // strict-origin-when-cross-origin: Send origin only for cross-origin requests
        headers["Referrer-Policy"] = "strict-origin-when-cross-origin";

        // Disable unnecessary browser features
        // Cameras, microphones, etc. not needed for a price monitor
        headers["Permissions-Policy"] = 
            "accelerometer=(), camera=(), geolocation=(), gyroscope=(), " +
            "magnetometer=(), microphone=(), payment=(), usb=()";

        // Cache control for API responses
        // Price data should not be cached as it changes constantly
        headers.CacheControl = "no-store, no-cache, must-revalidate";
        headers.Pragma = "no-cache";

        return next(context);
    }
}

/// <summary>
/// Extension methods for registering security headers middleware.
/// </summary>
public static class SecurityHeadersMiddlewareExtensions
{
    public static IApplicationBuilder UseSecurityHeaders(this IApplicationBuilder app)
    {
        return app.UseMiddleware<SecurityHeadersMiddleware>();
    }
}
