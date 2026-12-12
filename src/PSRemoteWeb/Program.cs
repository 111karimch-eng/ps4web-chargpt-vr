using System.Diagnostics;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

var builder = WebApplication.CreateBuilder(args);
builder.WebHost.UseUrls("http://127.0.0.1:17861");
builder.Logging.ClearProviders();

var app = builder.Build();
var lifetime = app.Lifetime;

app.Use(async (context, next) =>
{
    // Defense in depth: only accept loopback clients.
    if (context.Connection.RemoteIpAddress is { } remote && !IPAddress.IsLoopback(remote))
    {
        context.Response.StatusCode = StatusCodes.Status403Forbidden;
        return;
    }

    context.Response.Headers["X-Content-Type-Options"] = "nosniff";
    context.Response.Headers["X-Frame-Options"] = "DENY";
    context.Response.Headers["Referrer-Policy"] = "no-referrer";
    context.Response.Headers["Content-Security-Policy"] =
        "default-src 'self'; style-src 'self'; script-src 'self'; img-src 'self' data:; media-src 'self' blob:; connect-src 'self'";
    await next();
});

app.MapGet("/api/status", () => Results.Json(new
{
    app = "PS Remote Web",
    state = "shell_ready",
    engine = "not_integrated",
    streaming = false,
    targetFps = 30,
    profile = "compatibility",
    message = "Chiaki 2.2.0 native streaming bridge is not integrated in this build."
}));

app.MapPost("/api/register", async (HttpRequest request) =>
{
    RegistrationRequest? input;
    try
    {
        input = await request.ReadFromJsonAsync<RegistrationRequest>();
    }
    catch
    {
        return Results.BadRequest(new { error = "Invalid JSON request." });
    }

    if (input is null ||
        string.IsNullOrWhiteSpace(input.Host) ||
        !Regex.IsMatch(input.Pin ?? "", @"^\d{8}$") ||
        !IsBase64(input.AccountIdBase64 ?? ""))
    {
        return Results.BadRequest(new
        {
            error = "Enter a PS4 host/IP, a valid Base64 Account ID, and an 8-digit PIN."
        });
    }

    // Do not log or persist credentials. No Chiaki bridge is connected yet.
    return Results.Json(new
    {
        accepted = false,
        state = "engine_not_integrated",
        message = "Input validation passed, but PS4 registration is not available until the Chiaki native bridge is implemented."
    }, statusCode: StatusCodes.Status501NotImplemented);
});

app.MapPost("/api/connect", () => Results.Json(new
{
    connected = false,
    state = "engine_not_integrated",
    message = "No PS4 session has been started. The native Chiaki bridge is not included yet."
}, statusCode: StatusCodes.Status501NotImplemented));

app.MapPost("/api/disconnect", () => Results.Json(new
{
    disconnected = true,
    state = "idle"
}));

app.UseDefaultFiles();
app.UseStaticFiles();

app.MapFallbackToFile("index.html");

try
{
    await app.StartAsync();
    var url = "http://127.0.0.1:17861";
    Console.WriteLine($"PS Remote Web listening at {url}");
    OpenBrowser(url);
    await app.WaitForShutdownAsync();
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Unable to start local server: {ex.Message}");
    Environment.ExitCode = 1;
}
finally
{
    await app.StopAsync();
}

static bool IsBase64(string value)
{
    if (string.IsNullOrWhiteSpace(value) || value.Length > 512) return false;
    try
    {
        var bytes = Convert.FromBase64String(value);
        return bytes.Length > 0 && Convert.ToBase64String(bytes) == value;
    }
    catch (FormatException)
    {
        return false;
    }
}

static void OpenBrowser(string url)
{
    try
    {
        Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
    }
    catch
    {
        Console.WriteLine("Could not open the browser automatically. Open the URL above manually.");
    }
}

sealed record RegistrationRequest(string? Host, string? AccountIdBase64, string? Pin);
