using System.Text.Json;
using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;

// ─────────────────────────────────────────────────────────────
//  Cliente MCP en .NET: recorre el servidor Avengers MCP.
//  dotnet run                     → se conecta por HTTP a http://localhost:5000/mcp
//  dotnet run -- --stdio          → levanta el servidor como proceso hijo (stdio)
//  dotnet run -- --auto           → responde la autorización automáticamente
// ─────────────────────────────────────────────────────────────

var auto = args.Contains("--auto");

IClientTransport transport = args.Contains("--stdio")
    ? new StdioClientTransport(new()
    {
        Name = "avengers-mcp",
        Command = "dotnet",
        Arguments = ["run", "--project", "../AvengersMcp", "--", "--stdio"]
    })
    : new HttpClientTransport(new()
    {
        Endpoint = new Uri(Environment.GetEnvironmentVariable("MCP_URL") ?? "http://localhost:5000/mcp")
    });

await using var client = await McpClient.CreateAsync(transport, new McpClientOptions
{
    Handlers = new McpClientHandlers
    {
        // El servidor nos pide input del usuario (elicitation vía MRTR)
        ElicitationHandler = (request, ct) =>
        {
            Console.WriteLine($"\n{request?.Message}");

            bool confirmar = auto || Preguntar("Autorizo el despliegue (s/n)") is "s" or "si" or "sí";
            string nivel = auto ? "doomsday" : Preguntar("Nivel [sigiloso|total|doomsday]") ?? "total";

            return ValueTask.FromResult(new ElicitResult
            {
                Action = "accept",
                Content = new Dictionary<string, JsonElement>
                {
                    ["confirmar"] = JsonSerializer.SerializeToElement(confirmar),
                    ["nivel"] = JsonSerializer.SerializeToElement(nivel)
                }
            });
        }
    }
});

Titulo($"Conectado a {client.ServerInfo.Title} (protocolo {client.NegotiatedProtocolVersion})");

Titulo("🛠️  Tools");
foreach (var tool in await client.ListToolsAsync())
    Console.WriteLine($"  • {tool.Name,-22} {tool.Description}");

Titulo("📚 Resources");
foreach (var resource in await client.ListResourcesAsync())
    Console.WriteLine($"  • {resource.Uri,-32} {resource.Title}");
foreach (var template in await client.ListResourceTemplatesAsync())
    Console.WriteLine($"  • {template.UriTemplate,-32} {template.Title}");

Titulo("💬 Prompts");
foreach (var prompt in await client.ListPromptsAsync())
    Console.WriteLine($"  • {prompt.Name,-22} {prompt.Description}");

Titulo("📡 escanear_multiverso");
await Llamar("escanear_multiverso");

Titulo("🔎 obtener_ficha_heroe(\"Black Panther\")");
await Llamar("obtener_ficha_heroe", new() { ["heroe"] = "Black Panther" });

Titulo("🔎 obtener_ficha_heroe(\"Iron Man\")");
await Llamar("obtener_ficha_heroe", new() { ["heroe"] = "Iron Man" });

Titulo("🧠 armar_escuadron(inc-002)");
await Llamar("armar_escuadron", new() { ["incursionId"] = "inc-002", ["tamanio"] = 3 });

Titulo("🚀 desplegar_escuadron(inc-002)");
await Llamar("desplegar_escuadron", new() { ["incursionId"] = "inc-002", ["heroes"] = new[] { "reed", "sue", "loki" } });

Titulo("📄 shield://heroes/thor");
var expediente = await client.ReadResourceAsync("shield://heroes/thor");
Console.WriteLine(((TextResourceContents)expediente.Contents[0]).Text);

Titulo("💬 briefing_de_mision(inc-005)");
var briefing = await client.GetPromptAsync("briefing_de_mision", new Dictionary<string, object?> { ["incursionId"] = "inc-005" });
foreach (var message in briefing.Messages)
    Console.WriteLine($"[{message.Role}] {((TextContentBlock)message.Content).Text}");

async Task Llamar(string tool, Dictionary<string, object?>? argumentos = null)
{
    var resultado = await client.CallToolAsync(tool, argumentos);
    Console.WriteLine(resultado.StructuredContent is { } json
        ? JsonSerializer.Serialize(json, new JsonSerializerOptions { WriteIndented = true, Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping })
        : string.Join("\n", resultado.Content.OfType<TextContentBlock>().Select(t => t.Text)));
}

static void Titulo(string texto) => Console.WriteLine($"\n── {texto} ──");

static string? Preguntar(string texto)
{
    Console.Write($"  {texto}: ");
    return Console.ReadLine()?.Trim().ToLowerInvariant();
}
