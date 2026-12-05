using AvengersMcp.Datos;
using AvengersMcp.Prompts;
using AvengersMcp.Resources;
using AvengersMcp.Tools;
using ModelContextProtocol.Protocol;

// ─────────────────────────────────────────────────────────────
//  Avengers MCP · Centro de Mando Anti-Doom
//  dotnet run              → servidor remoto (Streamable HTTP)
//  dotnet run -- --stdio   → servidor local (stdio)
// ─────────────────────────────────────────────────────────────

if (args.Contains("--stdio"))
{
    var host = Host.CreateApplicationBuilder(args);

    // stdout es el canal del protocolo: todos los logs van a stderr
    host.Logging.AddConsole(o => o.LogToStandardErrorThreshold = LogLevel.Trace);

    host.Services
        .AddCentroDeMando()
        .WithStdioServerTransport();

    await host.Build().RunAsync();
    return;
}

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddCentroDeMando()
    .WithHttpTransport(); // En el SDK 2.x es stateless por defecto

var app = builder.Build();

app.MapMcp("/mcp");
app.MapGet("/", () => "🛡️ Avengers MCP en línea. Endpoint MCP: /mcp");

app.Run();

static class CentroDeMandoExtensions
{
    public static IMcpServerBuilder AddCentroDeMando(this IServiceCollection services)
    {
        services.AddSingleton<CuartelGeneral>();

        return services
            .AddMcpServer(options =>
            {
                options.ServerInfo = new Implementation
                {
                    Name = "avengers-mcp",
                    Title = "Avengers · Centro de Mando Anti-Doom",
                    Version = "1.0.0"
                };
                options.ServerInstructions =
                    "Eres el asistente táctico de los Avengers. Usa las herramientas para " +
                    "escanear el multiverso, consultar héroes y armar escuadrones contra Doom.";
            })
            .WithTools<HeroesTools>()
            .WithTools<MultiversoTools>()
            .WithTools<MisionTools>()
            .WithResources<ArchivosShield>()
            .WithPrompts<Briefings>();
    }
}
