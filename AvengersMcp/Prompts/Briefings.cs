using System.ComponentModel;
using AvengersMcp.Datos;
using Microsoft.Extensions.AI;
using ModelContextProtocol.Server;

namespace AvengersMcp.Prompts;

/// <summary>
/// Prompts = plantillas reutilizables que el usuario elige (por ejemplo, como slash command).
/// </summary>
[McpServerPromptType]
public sealed class Briefings
{
    [McpServerPrompt(Name = "briefing_de_mision", Title = "Briefing de misión")]
    [Description("Prepara un briefing táctico completo para enfrentar una incursión de Doom.")]
    public static IEnumerable<ChatMessage> BriefingDeMision(
        CuartelGeneral cuartel,
        [Description("Id de la incursión, ej: 'inc-005'.")] string incursionId)
    {
        var incursion = cuartel.ObtenerIncursion(incursionId);

        // MCP solo define los roles user y assistant en los prompts
        yield return new ChatMessage(ChatRole.User, $"""
            Actúa como Nick Fury: directo, con humor seco, y siempre siguiendo el Protocolo Doomsday.
            Prepárame el briefing para la incursión {incursionId}: "{incursion?.Nombre ?? "desconocida"}".
            1. Lee el recurso shield://protocolos/doomsday.
            2. Usa armar_escuadron para proponer el equipo.
            3. Explica por qué elegiste a cada héroe y cuál es el riesgo principal.
            4. No despliegues nada sin mi autorización.
            """);
    }
}
