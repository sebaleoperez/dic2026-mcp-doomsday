using System.ComponentModel;
using System.Text.Json;
using AvengersMcp.Datos;
using AvengersMcp.Modelos;
using ModelContextProtocol;
using ModelContextProtocol.Protocol;
using ModelContextProtocol.Server;

namespace AvengersMcp.Tools;

public sealed class MisionTools
{
    private const string ClaveAutorizacion = "autorizacion";

    [McpServerTool(Name = "desplegar_escuadron", Title = "Desplegar escuadrón", Destructive = true, UseStructuredContent = true)]
    [Description("Despliega un escuadrón contra una incursión. Requiere la autorización del usuario (Nick Fury).")]
    public static ReporteDeMision DesplegarEscuadron(
        RequestContext<CallToolRequestParams> context,
        CuartelGeneral cuartel,
        [Description("Id de la incursión, ej: 'inc-002'.")] string incursionId,
        [Description("Ids de los héroes a desplegar, ej: ['reed', 'sue'].")] string[] heroes,
        [Description("Solo para clientes sin soporte de MRTR: 'sigiloso', 'total' o 'doomsday'.")] string? nivelDeRespuesta = null)
    {
        var incursion = cuartel.ObtenerIncursion(incursionId)
            ?? throw new McpException($"No existe la incursión '{incursionId}'.");

        var desconocidos = heroes.Where(id => !cuartel.Existe(id)).ToArray();
        if (desconocidos.Length > 0)
            throw new McpException($"Héroes desconocidos: {string.Join(", ", desconocidos)}. Usa los ids de listar_heroes.");

        // ── Multi Round-Trip Requests (MCP 2026-07-28 · SDK 2.x) ─────────────
        // Segunda vuelta: el cliente reintenta la llamada con la respuesta del usuario.
        if (context.Params?.InputResponses?.TryGetValue(ClaveAutorizacion, out var respuesta) == true)
        {
            var resultado = respuesta.Deserialize(InputResponse.ElicitResultJsonTypeInfo);

            if (resultado is not { IsAccepted: true, Content: { } datos } ||
                !datos.TryGetValue("confirmar", out var confirmar) || confirmar.ValueKind != JsonValueKind.True)
            {
                return new(Codigo(), incursion.Nombre, [], "ninguno", "Despliegue cancelado por Nick Fury.");
            }

            nivelDeRespuesta = datos.TryGetValue("nivel", out var nivel) ? nivel.GetString() : "total";
        }
        // Primera vuelta: le pedimos al cliente que consulte al usuario.
        else if (nivelDeRespuesta is null)
        {
            // En 2026-07-28 no hay initialize: las capabilities del cliente viajan en el _meta de cada request
            var capabilities = context.JsonRpcRequest.Context?.ClientCapabilities ?? context.Server.ClientCapabilities;

            if (!context.Server.IsMrtrSupported || capabilities?.Elicitation is null)
                throw new McpException("Este cliente no puede consultar al usuario: indica 'nivelDeRespuesta' explícitamente.");

            throw new InputRequiredException(
                inputRequests: new Dictionary<string, InputRequest>
                {
                    [ClaveAutorizacion] = InputRequest.ForElicitation(PedidoDeAutorizacion(incursion, heroes))
                },
                requestState: incursion.Id); // opaco: el cliente nos lo devuelve tal cual
        }

        cuartel.MarcarEnMision(heroes);

        return new ReporteDeMision(
            Codigo(),
            incursion.Nombre,
            heroes,
            nivelDeRespuesta ?? "total",
            $"¡Avengers, unidos! Escuadrón en camino a {incursion.Universo}.");
    }

    private static ElicitRequestParams PedidoDeAutorizacion(Incursion incursion, string[] heroes) => new()
    {
        Message = $"⚠️ Nick Fury: ¿autorizas desplegar a {string.Join(", ", heroes)} contra \"{incursion.Nombre}\" (amenaza {incursion.Nivel}/10)?",
        RequestedSchema = new()
        {
            Properties = new Dictionary<string, ElicitRequestParams.PrimitiveSchemaDefinition>
            {
                ["confirmar"] = new ElicitRequestParams.BooleanSchema
                {
                    Title = "Autorizo el despliegue",
                    Default = false
                },
                ["nivel"] = new ElicitRequestParams.TitledSingleSelectEnumSchema
                {
                    Title = "Nivel de respuesta",
                    OneOf =
                    [
                        new() { Const = "sigiloso", Title = "🥷 Sigiloso" },
                        new() { Const = "total",    Title = "💥 Respuesta total" },
                        new() { Const = "doomsday", Title = "☢️ Protocolo Doomsday" }
                    ]
                }
            },
            Required = ["confirmar", "nivel"]
        }
    };

    private static string Codigo() => $"AVG-{Random.Shared.Next(1000, 9999)}";
}
