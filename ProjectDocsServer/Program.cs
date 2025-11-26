using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ModelContextProtocol.Server;
using ProjectDocsServer;

var builder = Host.CreateApplicationBuilder(args);

// Configure logging to stderr (required for MCP)
builder.Logging.AddConsole(options =>
{
    options.LogToStandardErrorThreshold = LogLevel.Trace;
});

// Register MCP server with STDIO transport
builder.Services
    .AddMcpServer()
    .WithResources<ProjectResources>()
    .WithStdioServerTransport()
    .WithHttpTransport()
    .WithResourcesFromAssembly();

var app = builder.Build();
await app.RunAsync();