// See https://aka.ms/new-console-template for more information
using ModelContextProtocol.Client;
using Microsoft.SemanticKernel;



internal class Program
{
    private static async Task Main(string[] args)
    {
        Console.WriteLine("Hello, World!");
        var clinetTransport = new StdioClientTransport(new StdioClientTransportOptions
        {
            Name = "MCP-Server",
            Command = "dotnet",
            Arguments = ["run", "--project", "E:\\MCPServer", "--no-build"],
        });
        var mcpClient = await McpClient.CreateAsync(clinetTransport);
        var tools = await mcpClient.ListToolsAsync().ConfigureAwait(false);
        foreach (var tool in tools)
        {
            Console.WriteLine($"{tool.Name} - {tool.Description}");
        }
        var kernel = CreateBuilder();
        kernel.Plugins.AddFromFunctions("MCP-Server", tools.Select(aiFunction => aiFunction.AsKernelFunction()));

    }
    private static Kernel CreateBuilder()
    {
        // Config config = new Config();
        var builder = Kernel.CreateBuilder();
        return builder.Build();
    }
}