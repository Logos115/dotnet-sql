using System.IO;
using Microsoft.AspNetCore.DataProtection;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDistributedSqlServerCache(options =>
{
    options.ConnectionString = builder.Configuration.GetConnectionString("SessionDb")
        ?? throw new InvalidOperationException("Connection string 'SessionDb' is missing.");
    options.SchemaName = "dbo";
    options.TableName = "SessionCache";
    options.DefaultSlidingExpiration = TimeSpan.FromHours(1);
});

builder.Services.AddSession(options =>
{
    options.Cookie.Name = ".SharedSqlSessionDemo.Session";
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.IdleTimeout = TimeSpan.FromMinutes(30);
});

var keyRingPath = builder.Configuration["DataProtection:KeyRingPath"];
if (!string.IsNullOrWhiteSpace(keyRingPath))
{
    Directory.CreateDirectory(keyRingPath);
    builder.Services
        .AddDataProtection()
        .PersistKeysToFileSystem(new DirectoryInfo(keyRingPath))
        .SetApplicationName("SharedSqlSessionDemo");
}

var app = builder.Build();

app.UseHttpsRedirection();
app.UseSession();

app.MapGet("/", (HttpContext context, IConfiguration config) =>
{
    var instance = config["InstanceName"] ?? Environment.MachineName;
    var currentCount = context.Session.GetInt32("counter") ?? 0;
    var nextCount = currentCount + 1;
    context.Session.SetInt32("counter", nextCount);

    var sessionGuid = context.Session.GetString("session_guid");
    if (string.IsNullOrWhiteSpace(sessionGuid))
    {
        sessionGuid = Guid.NewGuid().ToString("D");
        context.Session.SetString("session_guid", sessionGuid);
    }

    return Results.Json(new
    {
        instance,
        sessionId = context.Session.Id,
        counter = nextCount,
        sessionGuid,
        utc = DateTimeOffset.UtcNow
    });
});

app.MapGet("/peek", (HttpContext context, IConfiguration config) =>
{
    var instance = config["InstanceName"] ?? Environment.MachineName;
    return Results.Json(new
    {
        instance,
        sessionId = context.Session.Id,
        counter = context.Session.GetInt32("counter"),
        sessionGuid = context.Session.GetString("session_guid"),
        utc = DateTimeOffset.UtcNow
    });
});

app.Run();
