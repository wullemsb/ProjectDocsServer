using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using ModelContextProtocol;
using ModelContextProtocol.Protocol;
using ModelContextProtocol.Server;
using System.ComponentModel;

namespace ProjectDocsServer;

[McpServerResourceType]
public class ProjectResources
{
    private readonly ILogger<ProjectResources> _logger;

    public ProjectResources(ILogger<ProjectResources> logger)
    {
        _logger = logger;
    }

    [McpServerResource(UriTemplate = "project://readme")]
    [Description("Returns the project README file content")]
    public string GetReadme()
    {
        _logger.LogInformation("GetReadme called");

        return """
        # Project Documentation Server
        
        This is a sample MCP server that demonstrates how to expose
        project documentation as resources.
        
        ## Features
        - Static resource access
        - Dynamic file retrieval
        - Configuration viewing
        """;
    }

    [McpServerResource(UriTemplate = "project://config")]
    [Description("Returns the project configuration")]
    public string GetConfiguration()
    {
        return """
        {
          "projectName": "ProjectDocsServer",
          "version": "1.0.0",
          "environment": "development",
          "logLevel": "Information"
        }
        """;
    }

    [McpServerResource(UriTemplate = "project://file/{path}")]
    [Description("Returns the content of a file at the specified path")]
    public async Task<string> GetFileContent(
    [Description("The relative file path")] string path)
    {
        try
        {
            // Security: Only allow access to files in current directory
            var fullPath = Path.GetFullPath(path);
            var baseDir = Directory.GetCurrentDirectory();

            if (!fullPath.StartsWith(baseDir))
            {
                return "Error: Access denied - path outside project directory";
            }

            if (!File.Exists(fullPath))
            {
                return $"Error: File not found - {path}";
            }

            return await File.ReadAllTextAsync(fullPath);
        }
        catch (Exception ex)
        {
            return $"Error reading file: {ex.Message}";
        }
    }

    [McpServerResource(UriTemplate = "project://logs/{date}")]
    [Description("Returns application logs for a specific date")]
    public string GetLogsByDate(
        [Description("Date in yyyy-MM-dd format")] string date)
    {
        // In a real application, you'd read from actual log files
        return $"""
    Application Logs for {date}
    ========================================
    
    [10:15:32] INFO: Application started
    [10:15:33] INFO: MCP server initialized
    [10:15:34] INFO: Listening for connections
    [11:23:45] INFO: Resource requested: project://readme
    [11:23:46] INFO: Resource delivered successfully
    [14:30:12] WARN: High memory usage detected
    [14:30:15] INFO: Garbage collection completed
    """;
    }

    [McpServerResource(UriTemplate = "project://files/list")]
    [Description("Returns a list of all files in the project")]
    public ReadResourceResult ListProjectFiles()
    {
        var files = Directory.GetFiles(Directory.GetCurrentDirectory(), "*.*",
            SearchOption.AllDirectories);

        var fileList = string.Join("\n", files.Select(f =>
            Path.GetRelativePath(Directory.GetCurrentDirectory(), f)));

        return new ReadResourceResult
        {
            Contents =
            [
                new TextResourceContents
            {
                Uri = "project://files/list",
                MimeType = "text/plain",
                Text = $"Project Files:\n{fileList}"
            }
            ]
        };
    }

    [McpServerResource(UriTemplate = "project://stats")]
    [Description("Returns project statistics in JSON format")]
    public ReadResourceResult GetProjectStats()
    {
        var stats = new
        {
            totalFiles = Directory.GetFiles(Directory.GetCurrentDirectory()).Length,
            totalDirectories = Directory.GetDirectories(Directory.GetCurrentDirectory()).Length,
            timestamp = DateTime.UtcNow,
            projectSize = CalculateProjectSize()
        };

        var json = System.Text.Json.JsonSerializer.Serialize(stats,
            new System.Text.Json.JsonSerializerOptions { WriteIndented = true });

        return new ReadResourceResult
        {
            Contents =
            [
                new TextResourceContents
            {
                Uri = "project://stats",
                MimeType = "application/json",
                Text = json
            }
            ]
        };
    }

    private string CalculateProjectSize()
    {
        var totalBytes = Directory.GetFiles(Directory.GetCurrentDirectory(), "*.*",
            SearchOption.AllDirectories)
            .Sum(f => new FileInfo(f).Length);

        return totalBytes < 1024 * 1024
            ? $"{totalBytes / 1024} KB"
            : $"{totalBytes / (1024 * 1024)} MB";
    }

    [McpServerResource(UriTemplate = "project://analyze")]
    [Description("Performs deep analysis of the project codebase")]
    public async Task<string> AnalyzeProject(
    IProgress<ProgressNotificationValue> progress)
    {
        progress.Report(new ProgressNotificationValue
        {
            Progress = 0,
            Total = 100
        });

        // Simulate analysis steps
        await Task.Delay(1000);
        progress.Report(new ProgressNotificationValue
        {
            Progress = 25,
            Total = 100
        });

        await Task.Delay(1000);
        progress.Report(new ProgressNotificationValue
        {
            Progress = 50,
            Total = 100
        });

        await Task.Delay(1000);
        progress.Report(new ProgressNotificationValue
        {
            Progress = 100,
            Total = 100
        });

        return "Analysis complete: 42 files analyzed, 0 issues found";
    }

    [McpServerResource(UriTemplate = "project://diagram")]
    [Description("Returns a project architecture diagram")]
    public ReadResourceResult GetDiagram()
    {
        // Read an actual image file
        byte[] imageBytes = File.ReadAllBytes("architecture-diagram.png");
        string base64Image = Convert.ToBase64String(imageBytes);

        return new ReadResourceResult
        {
            Contents =
            [
                new BlobResourceContents
            {
                Uri = "project://diagram",
                MimeType = "image/png",
                Blob = base64Image
            }
            ]
        };
    }
}